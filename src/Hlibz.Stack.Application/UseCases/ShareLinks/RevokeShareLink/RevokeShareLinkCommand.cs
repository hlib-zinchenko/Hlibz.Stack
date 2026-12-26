namespace Hlibz.Stack.Application.UseCases.ShareLinks.RevokeShareLink;

/// <summary>Stops a share link working, for good.</summary>
/// <param name="TodoListId">The list's id.</param>
/// <param name="ShareLinkId">The link's id.</param>
public sealed record RevokeShareLinkCommand(TodoListId TodoListId, ShareLinkId ShareLinkId) : IUseCase;
