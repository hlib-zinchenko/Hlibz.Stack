using Hlibz.Stack.Core.TodoLists;

namespace Hlibz.Stack.Core.Repositories;

/// <summary>Loads todo lists' share links to change them, and stages new ones.</summary>
public interface IShareLinkRepository
{
    /// <summary>Loads a link.</summary>
    /// <param name="id">The link's id.</param>
    /// <param name="cancellationToken">Cancels the load.</param>
    /// <returns>The link; <see langword="null"/> when there's none with that id.</returns>
    Task<ShareLink?> GetByIdAsync(ShareLinkId id, CancellationToken cancellationToken);

    /// <summary>Loads a link by its token.</summary>
    /// <param name="token">The token.</param>
    /// <param name="cancellationToken">Cancels the load.</param>
    /// <returns>The link; <see langword="null"/> when no link has that token.</returns>
    Task<ShareLink?> GetByTokenAsync(string token, CancellationToken cancellationToken);

    /// <summary>Stages a new link, saved with the unit of work.</summary>
    /// <param name="shareLink">The link.</param>
    void Add(ShareLink shareLink);
}
