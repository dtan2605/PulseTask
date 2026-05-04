using AI.TaskProcessingPlatform.Application.Interfaces.Security;
using AI.TaskProcessingPlatform.Application.Interfaces.System;
using AI.TaskProcessingPlatform.Application.Services;
using AI.TaskProcessingPlatform.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AI.TaskProcessingPlatform.Infrastructure.Persistence;

public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection") ??
            "Server=localhost;Port=3306;Database=TaskProcessingPlatformDb;User=taskplatform;Password=ChangeMe123!;SslMode=Disabled;AllowPublicKeyRetrieval=True";

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseMySQL(connectionString);

        return new AppDbContext(
            optionsBuilder.Options,
            new SystemDateTimeProvider(),
            new DesignTimeCurrentUserService());
    }

    private sealed class DesignTimeCurrentUserService : ICurrentUserService
    {
        public Guid? UserId => null;

        public string? Role => null;

        public bool IsAuthenticated => false;
    }
}
