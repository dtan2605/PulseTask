using AI.TaskProcessingPlatform.Application.Interfaces.Persistence;
using AI.TaskProcessingPlatform.Application.Interfaces.Security;
using AI.TaskProcessingPlatform.Application.Interfaces.System;
using AI.TaskProcessingPlatform.Domain.Common;
using AI.TaskProcessingPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AI.TaskProcessingPlatform.Infrastructure.Persistence.Context;

public class AppDbContext : DbContext, IUnitOfWork
{
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ICurrentUserService _currentUserService;

    public AppDbContext(
        DbContextOptions<AppDbContext> options,
        IDateTimeProvider dateTimeProvider,
        ICurrentUserService currentUserService)
        : base(options)
    {
        _dateTimeProvider = dateTimeProvider;
        _currentUserService = currentUserService;
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<TaskItem> TaskItems => Set<TaskItem>();

    public DbSet<TaskResult> TaskResults => Set<TaskResult>();

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditing();
        return await base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                continue;
            }

            modelBuilder.Entity(entityType.ClrType).Ignore(nameof(BaseEntity.DomainEvents));
        }

        base.OnModelCreating(modelBuilder);
    }

    private void ApplyAuditing()
    {
        var utcNow = _dateTimeProvider.UtcNow;
        var userId = _currentUserService.UserId;

        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Property(x => x.CreatedAt).CurrentValue = utcNow;

                if (userId.HasValue && userId.Value != Guid.Empty)
                {
                    entry.Property(x => x.CreatedBy).CurrentValue = userId.Value;
                }
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Property(x => x.UpdatedAt).CurrentValue = utcNow;

                if (userId.HasValue && userId.Value != Guid.Empty)
                {
                    entry.Property(x => x.UpdatedBy).CurrentValue = userId.Value;
                }
            }
        }
    }
}
