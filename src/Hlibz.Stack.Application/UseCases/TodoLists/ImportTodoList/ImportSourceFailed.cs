namespace Hlibz.Stack.Application.UseCases.TodoLists.ImportTodoList;

/// <summary>
/// The address answered, but with an HTTP error or a redirect (which imports don't follow) rather
/// than the checklist.
/// </summary>
/// <param name="Url">The address.</param>
/// <param name="StatusCode">The HTTP status code it answered with.</param>
[Error("stack_1018", ResultStatus.BadGateway, "The import source answered with an error.")]
public sealed record ImportSourceFailed(string Url, int StatusCode) : Error;
