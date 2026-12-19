namespace Hlibz.Stack.Application.UseCases.TodoLists.ImportTodoList;

/// <summary>The address answered with something that isn't a Markdown checklist a todo list can hold.</summary>
/// <param name="Url">The address.</param>
/// <param name="Problem">What's wrong with it.</param>
[Error("stack_1019", ResultStatus.BadGateway, "The import source sent something that isn't a Markdown checklist.")]
public sealed record ImportSourceUnusable(string Url, string Problem) : Error;
