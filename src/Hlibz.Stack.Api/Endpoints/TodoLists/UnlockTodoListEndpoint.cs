using Hlibz.Stack.Application.Dto;
using Hlibz.Stack.Application.UseCases.TodoLists.UnlockTodoList;

namespace Hlibz.Stack.Api.Endpoints.TodoLists;

/// <summary>Unlocks a todo list, so it can change again.</summary>
internal sealed class UnlockTodoListEndpoint : IEndpoint<TodoListsEndpointGroup>
{
    public RouteHandlerBuilder Map(IEndpointRouteBuilder group) =>
        group.MapDelete("{id}/lock", HandleAsync)
            .WithSummary("Unlocks a todo list.");

    private static Task<Result<TodoListDetailDto, UnlockTodoListError>> HandleAsync(
        TodoListId id,
        [FromServices] IUnlockTodoListCommandHandler handler,
        CancellationToken cancellationToken) =>
        handler.HandleAsync(new UnlockTodoListCommand(id), cancellationToken);
}
