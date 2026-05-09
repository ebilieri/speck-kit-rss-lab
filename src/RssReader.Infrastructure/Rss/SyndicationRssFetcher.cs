using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.ServiceModel.Syndication;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using Microsoft.Extensions.Logging;
using RssReader.Application.Ports;

namespace RssReader.Infrastructure.Rss;

public sealed partial class SyndicationRssFetcher : IRssFetcher
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<SyndicationRssFetcher> _logger;

    // Maps Portuguese day/month abbreviations used in non-standard feeds (e.g. UOL)
    // to RFC 822 English names expected by System.ServiceModel.Syndication.
    private static readonly (string PtBr, string En)[] s_ptBrDates =
    [
        ("Dom,", "Sun,"), ("Seg,", "Mon,"), ("Ter,", "Tue,"),
        ("Qua,", "Wed,"), ("Qui,", "Thu,"), ("Sex,", "Fri,"), ("Sáb,", "Sat,"),
        (" Fev ", " Feb "), (" Abr ", " Apr "), (" Mai ", " May "),
        (" Ago ", " Aug "), (" Set ", " Sep "), (" Out ", " Oct "),
        (" Dez ", " Dec "),
    ];

    [GeneratedRegex(@"<pubDate>([^<]*)</pubDate>", RegexOptions.IgnoreCase)]
    private static partial Regex PubDateRegex();

    // Matches <link> elements wrapping CDATA content with surrounding whitespace (e.g. UOL feeds).
    // System.ServiceModel.Syndication calls new Uri(text) on item links, which throws on leading/trailing whitespace.
    [GeneratedRegex(@"<link>\s*<!\[CDATA\[\s*(.*?)\s*\]\]>\s*</link>", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex CDataLinkRegex();

    // Matches <rss> (no version attribute) or <rss version=""> (empty version),
    // both of which are rejected by Rss20FeedFormatter.
    [GeneratedRegex(@"<rss(?:\s+version="""")?>"  , RegexOptions.IgnoreCase)]
    private static partial Regex InvalidRssVersionRegex();

    public SyndicationRssFetcher(
        HttpClient httpClient,
        ILogger<SyndicationRssFetcher> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<RssFetchResult> FetchAsync(string url, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching feed from {FeedUrl}", url);
        try
        {
            using var response = await _httpClient.GetAsync(url, cancellationToken);
            _logger.LogInformation("HTTP {StatusCode} from {FeedUrl}", (int)response.StatusCode, url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            content = NormalizeContent(content);
            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null
            };

            using var stringReader = new StringReader(content);
            using var reader = XmlReader.Create(stringReader, settings);
            var feed = SyndicationFeed.Load(reader);

            if (feed is null)
            {
                return new RssFetchResult(null, Array.Empty<RssItem>());
            }

            var items = feed.Items
                .Select(item => new RssItem(
                    item.Title?.Text ?? string.Empty,
                    item.Links.FirstOrDefault()?.Uri?.ToString() ?? string.Empty,
                    item.Summary?.Text,
                    item.PublishDate != DateTimeOffset.MinValue ? item.PublishDate : null))
                .ToList();

            _logger.LogInformation("Fetched {ItemCount} items from {FeedUrl}", items.Count, url);

            return new RssFetchResult(feed.Title?.Text, items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch or parse feed {FeedUrl}: {ExceptionType} - {Message}",
                url, ex.GetType().Name, ex.Message);
            throw;
        }
    }

    private static string NormalizeContent(string content)
    {
        // Fix feeds with missing or empty RSS version attribute which Rss20FeedFormatter rejects.
        content = InvalidRssVersionRegex().Replace(content, "<rss version=\"2.0\">");
        // Strip whitespace inside CDATA-wrapped <link> elements so URI parsing does not throw.
        content = CDataLinkRegex().Replace(content, m => $"<link>{m.Groups[1].Value.Trim()}</link>");
        // Translate PT-BR day/month names to English for RFC 822 date parsing.
        content = NormalizePubDates(content);
        return content;
    }

    private static string NormalizePubDates(string content)
    {
        return PubDateRegex().Replace(content, m =>
        {
            var date = m.Groups[1].Value;
            foreach (var (ptBr, en) in s_ptBrDates)
                date = date.Replace(ptBr, en, StringComparison.Ordinal);
            return $"<pubDate>{date}</pubDate>";
        });
    }
}
