namespace Hlibz.Stack.Application.UseCases.TodoLists.ImportTodoList;

/// <summary>The address didn't answer in time.</summary>
/// <param name="Url">The address.</param>
[Error("stack_1020", ResultStatus.GatewayTimeout, "The import source didn't answer in time.")]
public sealed record ImportSourceTimedOut(string Url) : Error;
