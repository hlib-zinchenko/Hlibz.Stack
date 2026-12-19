using Hlibz.Stack.Application.Dto;
using Hlibz.Stack.Application.UseCases.TodoLists.ImportTodoList;

namespace Hlibz.Stack.Api.Endpoints.TodoLists;

/// <summary>
/// Creates a todo list from a Markdown checklist at an https address on an allowed host, in the
/// format the export writes. The source's failures are the dependency statuses: an HTTP error or
/// something that isn't a checklist is <c>502</c>, no answer in time <c>504</c>, a host that can't
/// be reached <c>503</c>.
/// </summary>
internal sealed class ImportTodoListEndpoint : IEndpoint<TodoListsEndpointGroup>
{
    public RouteHandlerBuilder Map(IEndpointRouteBuilder group) =>
        group.MapPost("import", HandleAsync)
            .WithSummary("Imports a todo list from a Markdown checklist.");

    private static Task<Result<TodoListDetailDto, ImportTodoListError>> HandleAsync(
        ImportTodoListCommand command,
        [FromServices] IImportTodoListCommandHandler handler,
        CancellationToken cancellationToken) =>
        handler.HandleAsync(command, cancellationToken);
}
