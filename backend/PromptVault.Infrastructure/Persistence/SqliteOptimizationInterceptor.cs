using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Hosting;
using System.Data.Common;

namespace PromptVault.Infrastructure.Persistence;

/// <summary>
/// EF Core interceptor to configure SQLite pragmas for production performance.
/// Applies Write-Ahead Logging (WAL) mode and other optimizations when connection opens.
/// </summary>
public class SqliteOptimizationInterceptor : DbConnectionInterceptor
{
    private readonly ILogger<SqliteOptimizationInterceptor> _logger;
    private readonly bool _isProduction;

    public SqliteOptimizationInterceptor(
        ILogger<SqliteOptimizationInterceptor> logger,
        IHostEnvironment environment)
    {
        _logger = logger;
        _isProduction = !environment.IsDevelopment();
    }

    public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
    {
        if (_isProduction && connection is SqliteConnection sqliteConnection)
        {
            ApplySqliteOptimizations(sqliteConnection);
        }

        base.ConnectionOpened(connection, eventData);
    }

    public override async Task ConnectionOpenedAsync(
        DbConnection connection,
        ConnectionEndEventData eventData,
        CancellationToken cancellationToken = default)
    {
        if (_isProduction && connection is SqliteConnection sqliteConnection)
        {
            ApplySqliteOptimizations(sqliteConnection);
        }

        await base.ConnectionOpenedAsync(connection, eventData, cancellationToken);
    }

    private void ApplySqliteOptimizations(SqliteConnection connection)
    {
        try
        {
            using var command = connection.CreateCommand();
            
            // Write-Ahead Logging for better concurrency
            command.CommandText = "PRAGMA journal_mode = WAL;";
            var journalMode = command.ExecuteScalar()?.ToString();
            
            // Balance between safety and performance
            command.CommandText = "PRAGMA synchronous = NORMAL;";
            command.ExecuteNonQuery();
            
            // 64MB cache (negative value = KB)
            command.CommandText = "PRAGMA cache_size = -64000;";
            command.ExecuteNonQuery();
            
            // Store temp tables in memory
            command.CommandText = "PRAGMA temp_store = MEMORY;";
            command.ExecuteNonQuery();
            
            // 256MB memory-mapped I/O for performance
            command.CommandText = "PRAGMA mmap_size = 268435456;";
            command.ExecuteNonQuery();
            
            // 5 second timeout for locks (5000 milliseconds)
            command.CommandText = "PRAGMA busy_timeout = 5000;";
            command.ExecuteNonQuery();
            
            // Foreign keys enforcement (should already be on, but ensure it)
            command.CommandText = "PRAGMA foreign_keys = ON;";
            command.ExecuteNonQuery();

            _logger.LogInformation(
                "SQLite production optimizations applied. Journal mode: {JournalMode}",
                journalMode
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to apply SQLite production optimizations"
            );
            // Don't throw - allow application to continue with default settings
        }
    }
}
