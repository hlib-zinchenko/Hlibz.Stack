using Hlibz.Stack.Application.Dto;
using Hlibz.Stack.Application.UseCases.TodoLists.RenameTodoList;

namespace Hlibz.Stack.Api.Endpoints.TodoLists;

/// <summary>
/// Renames a todo list. With <c>If-Match</c> (the <c>ETag</c> of <c>GET api/todo-lists/{id}</c>),
/// only if the list is still at that version: <c>412</c> when someone changed it since.
/// </summary>
internal sealed class RenameTodoListEndpoint : IEndpoint<TodoListsEndpointGroup>
{
    public RouteHandlerBuilder Map(IEndpointRouteBuilder group) =>
        group.MapPut("{id}", HandleAsync)
            .WithSummary("Renames a todo list.");

    private static Task<Result<TodoListDetailDto, RenameTodoListError>> HandleAsync(
        TodoListId id,
        TodoListChanges changes,
        [FromHeader(Name = "If-Match")] string? ifMatch,
        [FromServices] IRenameTodoListCommandHandler handler,
        CancellationToken cancellationToken) =>
        handler.HandleAsync(
            new RenameTodoListCommand(id, changes, EntityTags.VersionIn(ifMatch)),
            cancellationToken);
}
