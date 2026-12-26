namespace Hlibz.Stack.Application.UseCases.ShareLinks.GetSharedTodoList;

/// <summary>Reads a todo list through a share link, signed in or not.</summary>
/// <param name="Token">The token the link ends with.</param>
[Anonymous]
public sealed record GetSharedTodoListQuery([Required, MaxLength(ShareLink.TokenLength)] string Token) : IUseCase;
