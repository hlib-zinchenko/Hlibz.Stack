using Hlibz.Stack.Application.Dto;

namespace Hlibz.Stack.Application.ReadRepositories;

/// <summary>Reads todo lists' share links for display, never as tracked entities.</summary>
internal interface IShareLinkReadRepository
{
    /// <summary>Gets a list's links, newest first, revoked and expired ones too.</summary>
    /// <param name="todoListId">The list.</param>
    /// <param name="cancellationToken">Cancels the read.</param>
    /// <returns>The links.</returns>
    Task<IReadOnlyList<ShareLinkDto>> ListAsync(TodoListId todoListId, CancellationToken cancellationToken);
}
