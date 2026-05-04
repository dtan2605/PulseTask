using System.Data;
using System.Threading.RateLimiting;
using System.Text.Json.Serialization;
using AI.TaskProcessingPlatform.API.Middleware;
using AI.TaskProcessingPlatform.Application.Services;
using AI.TaskProcessingPlatform.Infrastructure;
using AI.TaskProcessingPlatform.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? ["http://localhost:3000"];

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 120,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));

    options.AddPolicy("AuthEndpoints", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 15,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
        .CreateLogger("DatabaseInitialization");
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await InitializeDatabaseAsync(dbContext, logger);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseHsts();
}

app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseCors("Frontend");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

static async Task InitializeDatabaseAsync(AppDbContext dbContext, ILogger logger, CancellationToken cancellationToken = default)
{
    var migrationsAssembly = dbContext.GetService<IMigrationsAssembly>();
    var databaseCreator = dbContext.Database.GetService<IRelationalDatabaseCreator>();
    var applicationTables = dbContext.Model.GetEntityTypes()
        .Select(entityType => entityType.GetTableName())
        .OfType<string>()
        .Where(tableName => !string.IsNullOrWhiteSpace(tableName))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToArray();

    var hasMigrations = migrationsAssembly?.Migrations?.Count > 0;
    if (hasMigrations)
    {
        await dbContext.Database.MigrateAsync(cancellationToken);
    }
    else
    {
        if (!await databaseCreator.ExistsAsync(cancellationToken))
        {
            await databaseCreator.CreateAsync(cancellationToken);
        }
    }

    var existingApplicationTableCount = await CountExistingApplicationTablesAsync(
        dbContext,
        applicationTables,
        cancellationToken);

    if (existingApplicationTableCount == applicationTables.Length)
    {
        return;
    }

    if (existingApplicationTableCount == 0)
    {
        logger.LogWarning(
            "Application database exists but no application tables were found. Creating tables directly.");
        await databaseCreator.CreateTablesAsync(cancellationToken);
        return;
    }

    throw new InvalidOperationException(
        $"Database schema is incomplete. Found {existingApplicationTableCount} of {applicationTables.Length} required tables.");
}

static async Task<int> CountExistingApplicationTablesAsync(
    AppDbContext dbContext,
    IReadOnlyCollection<string> applicationTables,
    CancellationToken cancellationToken)
{
    if (applicationTables.Count == 0)
    {
        return 0;
    }

    await using var connection = dbContext.Database.GetDbConnection();
    if (connection.State != ConnectionState.Open)
    {
        await connection.OpenAsync(cancellationToken);
    }

    var existingTableCount = 0;
    foreach (var tableName in applicationTables)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT COUNT(*)
            FROM INFORMATION_SCHEMA.TABLES
            WHERE TABLE_SCHEMA = DATABASE()
              AND TABLE_NAME = @tableName
            """;

        var parameter = command.CreateParameter();
        parameter.ParameterName = "@tableName";
        parameter.Value = tableName;
        command.Parameters.Add(parameter);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        if (Convert.ToInt32(result) > 0)
        {
            existingTableCount++;
        }
    }

    return existingTableCount;
}
