using System;

namespace RssReader.Domain.ValueObjects;

public sealed class FeedUrl : IEquatable<FeedUrl>
{
	public string Value { get; }

	private FeedUrl(string value)
	{
		Value = value;
	}

	public static bool TryCreate(string? input, out FeedUrl? feedUrl, out string? error)
	{
		feedUrl = null;
		error = null;

		if (string.IsNullOrWhiteSpace(input))
		{
			error = "Feed URL cannot be empty.";
			return false;
		}

		if (!Uri.TryCreate(input, UriKind.Absolute, out var uri) ||
			(uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
		{
			error = "Feed URL must be a valid HTTP/HTTPS URL.";
			return false;
		}

		feedUrl = new FeedUrl(uri.ToString());
		return true;
	}

	public bool Equals(FeedUrl? other)
	{
		if (other is null)
		{
			return false;
		}

		return StringComparer.OrdinalIgnoreCase.Equals(Value, other.Value);
	}

	public override bool Equals(object? obj)
	{
		return Equals(obj as FeedUrl);
	}

	public override int GetHashCode()
	{
		return StringComparer.OrdinalIgnoreCase.GetHashCode(Value);
	}

	public override string ToString()
	{
		return Value;
	}
}
