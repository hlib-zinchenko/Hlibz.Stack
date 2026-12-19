namespace Hlibz.Stack.Application.UseCases.TodoLists.ImportTodoList;

/// <summary>Fetches a Markdown checklist from an address, for an import. Infrastructure implements it over HTTP.</summary>
internal interface IChecklistSource
{
    /// <summary>Fetches the checklist's text.</summary>
    /// <param name="url">The address.</param>
    /// <param name="cancellationToken">Cancels the fetch.</param>
    /// <returns>The text; <see cref="Unavailable"/> when the address can't be reached at all.</returns>
    Task<Result<string, FetchChecklistError>> FetchAsync(string url, CancellationToken cancellationToken);
}
