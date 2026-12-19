namespace Hlibz.Stack.Application.UseCases.ShareLinks.CreateShareLink;

/// <summary>Makes a link anyone may read a todo list through, without signing in, for a while.</summary>
/// <param name="TodoListId">The list's id.</param>
/// <param name="Link">How long the link works.</param>
public sealed record CreateShareLinkCommand(TodoListId TodoListId, NewShareLink Link) : IUseCase;
