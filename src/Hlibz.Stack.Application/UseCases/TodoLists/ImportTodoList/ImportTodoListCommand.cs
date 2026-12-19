namespace Hlibz.Stack.Application.UseCases.TodoLists.ImportTodoList;

/// <summary>
/// Creates a todo list for the signed-in user from a Markdown checklist at an address: a
/// <c># Title</c> line, then <c>- [ ] item</c> or <c>- [x] item</c> lines, as the export writes.
/// </summary>
/// <param name="Url">The checklist's address: https, on one of the hosts imports are allowed from.</param>
public sealed record ImportTodoListCommand([Required, Url, MaxLength(ImportTodoListCommand.UrlMaxLength)] string Url) : IUseCase
{
    /// <summary>The longest address.</summary>
    public const int UrlMaxLength = 2000;
}
