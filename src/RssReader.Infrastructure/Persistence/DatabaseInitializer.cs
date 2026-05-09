using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace RssReader.Infrastructure.Persistence;

public sealed class DatabaseInitializer
{
	private readonly RssReaderDbContext _dbContext;
	private readonly ILogger<DatabaseInitializer> _logger;

	public DatabaseInitializer(RssReaderDbContext dbContext, ILogger<DatabaseInitializer> logger)
	{
		_dbContext = dbContext;
		_logger = logger;
	}

	public async Task InitializeAsync(CancellationToken cancellationToken)
	{
		_logger.LogInformation("Ensuring local database is created");
		await _dbContext.Database.EnsureCreatedAsync(cancellationToken);
		_logger.LogInformation("Local database ready");
	}
}
