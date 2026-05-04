using AI.TaskProcessingPlatform.Application.Interfaces.Persistence;
using AI.TaskProcessingPlatform.Domain.Entities;
using AI.TaskProcessingPlatform.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace AI.TaskProcessingPlatform.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _dbContext;

    public UserRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<User?> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);
    }

    public async Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        var normalizedUsername = username.Trim();

        return await _dbContext.Users
            .Include(x => x.RefreshTokens)
            .FirstOrDefaultAsync(x => x.Username == normalizedUsername, cancellationToken);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();

        return await _dbContext.Users
            .Include(x => x.RefreshTokens)
            .FirstOrDefaultAsync(x => x.Email == normalizedEmail, cancellationToken);
    }

    public async Task<User?> GetByRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        var normalizedToken = refreshToken.Trim();

        return await _dbContext.Users
            .Include(x => x.RefreshTokens)
            .FirstOrDefaultAsync(
                x => x.RefreshTokens.Any(token => token.Token == normalizedToken),
                cancellationToken);
    }

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        await _dbContext.Users.AddAsync(user, cancellationToken);
    }

    public void Update(User user)
    {
        var entry = _dbContext.Entry(user);
        if (entry.State == EntityState.Detached)
        {
            _dbContext.Users.Attach(user);
            entry.State = EntityState.Modified;
        }

        foreach (var refreshToken in user.RefreshTokens)
        {
            var refreshTokenEntry = _dbContext.Entry(refreshToken);
            if (refreshTokenEntry.State == EntityState.Added)
            {
                continue;
            }

            var refreshTokenExists = _dbContext.RefreshTokens
                .AsNoTracking()
                .Any(x => x.Id == refreshToken.Id);

            if (!refreshTokenExists)
            {
                refreshTokenEntry.State = EntityState.Added;
                continue;
            }

            if (refreshTokenEntry.State == EntityState.Detached)
            {
                _dbContext.RefreshTokens.Attach(refreshToken);
            }
        }
    }
}
