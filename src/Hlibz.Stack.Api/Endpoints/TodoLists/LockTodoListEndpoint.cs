using Hlibz.Stack.Application.Dto;
using Hlibz.Stack.Application.UseCases.TodoLists.LockTodoList;

namespace Hlibz.Stack.Api.Endpoints.TodoLists;

/// <summary>
/// Locks a todo list: renaming it, deleting it and changing its items are <c>423</c> until it's
/// unlocked. Reading, sharing and exporting it still work.
/// </summary>
internal sealed class LockTodoListEndpoint : IEndpoint<TodoListsEndpointGroup>
{
    public RouteHandlerBuilder Map(IEndpointRouteBuilder group) =>
        group.MapPut("{id}/lock", HandleAsync)
            .WithSummary("Locks a todo list.");

    private static Task<Result<TodoListDetailDto, LockTodoListError>> HandleAsync(
        TodoListId id,
        [FromServices] ILockTodoListCommandHandler handler,
        CancellationToken cancellationToken) =>
        handler.HandleAsync(new LockTodoListCommand(id), cancellationToken);
}
