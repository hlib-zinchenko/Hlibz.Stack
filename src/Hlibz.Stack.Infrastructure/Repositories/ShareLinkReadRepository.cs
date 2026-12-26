using Hlibz.Stack.Application.Dto;
using Hlibz.Stack.Application.ReadRepositories;
using Hlibz.Stack.Infrastructure.Database;

namespace Hlibz.Stack.Infrastructure.Repositories;

internal sealed class ShareLinkReadRepository(StackDbContext db) : IShareLinkReadRepository
{
    public async Task<IReadOnlyList<ShareLinkDto>> ListAsync(
        TodoListId todoListId,
        CancellationToken cancellationToken) =>
        await db.ShareLinks
            .AsNoTracking()
            .Where(link => link.TodoListId == todoListId)
            .OrderByDescending(link => link.CreatedAt)
            .Select(link => new ShareLinkDto
            {
                Id = link.Id,
                TodoListId = link.TodoListId,
                Token = link.Token,
                CreatedAt = link.CreatedAt,
                ExpiresAt = link.ExpiresAt,
                RevokedAt = link.RevokedAt,
            })
            .ToListAsync(cancellationToken);
}
