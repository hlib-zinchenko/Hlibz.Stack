namespace Hlibz.Stack.Application.UseCases.ShareLinks.GetShareLinks;

/// <summary>Lists a todo list's share links, newest first, revoked and expired ones too.</summary>
/// <param name="TodoListId">The list's id.</param>
public sealed record GetShareLinksQuery(TodoListId TodoListId) : IUseCase;
