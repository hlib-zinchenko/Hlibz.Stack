namespace Hlibz.Stack.Application.UseCases.ShareLinks.GetSharedTodoList;

/// <summary>No share link has the token: it was mistyped, or its list was deleted.</summary>
[Error("stack_1013", ResultStatus.NotFound, "No todo list is shared with this token.")]
public sealed record SharedTodoListNotFound : Error;
