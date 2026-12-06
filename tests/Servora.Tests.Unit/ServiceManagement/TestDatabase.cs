using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Servora.Application.Common;
using Servora.Infrastructure.Persistence;

namespace Servora.Tests.Unit.ServiceManagement;

/// <summary>In-memory SQLite database (one open connection) exposed as <see cref="IAppDbContextFactory"/>.</summary>
public sealed class TestDatabase : IAppDbContextFactory, IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<ServoraDbContext> _options;

    /// <summary>Initializes a new instance of the <see cref="TestDatabase"/> class and creates the schema.</summary>
    public TestDatabase()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
        _options = new DbContextOptionsBuilder<ServoraDbContext>().UseSqlite(_connection).AddInterceptors(new BeforeSaveInterceptor(this)).Options;
        using var db = new ServoraDbContext(_options);
        db.Database.EnsureCreated();
    }

    /// <summary>Gets or sets a callback that runs before a context saves (to simulate a concurrent writer).</summary>
    public Func<DbContext, Task>? BeforeSave { get; set; }

    /// <inheritdoc />
    public IAppDbContext CreateDbContext() => new ServoraDbContext(_options);

    /// <inheritdoc />
    public Task<IAppDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default) => Task.FromResult(CreateDbContext());

    /// <inheritdoc />
    public void Dispose() => _connection.Dispose();

    private sealed class BeforeSaveInterceptor(TestDatabase database) : SaveChangesInterceptor
    {
        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            if (database.BeforeSave is { } callback && eventData.Context is { } context)
            {
                await callback(context);
            }

            return result;
        }
    }
}
