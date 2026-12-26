using Hlibz.Stack.Infrastructure.Database;

namespace Hlibz.Stack.Infrastructure.Repositories;

internal sealed class ShareLinkRepository(StackDbContext db) : IShareLinkRepository
{
    public Task<ShareLink?> GetByIdAsync(ShareLinkId id, CancellationToken cancellationToken) =>
        db.ShareLinks.FirstOrDefaultAsync(link => link.Id == id, cancellationToken);

    public Task<ShareLink?> GetByTokenAsync(string token, CancellationToken cancellationToken) =>
        db.ShareLinks.FirstOrDefaultAsync(link => link.Token == token, cancellationToken);

    public void Add(ShareLink shareLink) => db.ShareLinks.Add(shareLink);
}
