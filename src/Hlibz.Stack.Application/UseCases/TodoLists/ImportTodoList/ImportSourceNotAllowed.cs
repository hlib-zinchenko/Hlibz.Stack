namespace Hlibz.Stack.Application.UseCases.TodoLists.ImportTodoList;

/// <summary>
/// The address isn't one imports may come from: only https, on the allowed hosts, so the server
/// never fetches from just anywhere (its own network, say) on a caller's behalf.
/// </summary>
/// <param name="Url">The address.</param>
/// <param name="AllowedHosts">The hosts imports may come from.</param>
[Error("stack_1017", ResultStatus.Error, "Todo lists are imported only from https addresses on the allowed hosts.")]
public sealed record ImportSourceNotAllowed(string Url, IReadOnlyList<string> AllowedHosts) : Error;
