using Hlibz.Stack.Application.Dto;
using Hlibz.Stack.Application.UseCases.ShareLinks.CreateShareLink;
using Hlibz.Stack.Application.UseCases.ShareLinks.GetSharedTodoList;
using Hlibz.Stack.Application.UseCases.ShareLinks.GetShareLinks;
using Hlibz.Stack.Application.UseCases.ShareLinks.RevokeShareLink;

namespace Hlibz.Stack.Mcp.Tools;

/// <summary>Links anyone may read a todo list through, without signing in, until they expire or are revoked.</summary>
[McpServerToolType]
internal static class ShareLinkTools
{
    [McpServerTool(Name = "create_share_link", Title = "Share a todo list", Destructive = false, Idempotent = false, OpenWorld = false, UseStructuredContent = true)]
    [Description("Makes a link anyone may read a todo list through, without signing in, for 1 to 30 days. Give the user the token: whoever has it may read the list.")]
    public static async Task<ShareLinkDto> CreateAsync(
        ICreateShareLinkCommandHandler handler,
        [Description("The list's id.")] Guid todoListId,
        [Description("How many days the link works, 1 to 30.")] int expiresInDays,
        CancellationToken cancellationToken = default) =>
        (await handler.HandleAsync(
            new CreateShareLinkCommand(TodoListId.From(todoListId), new NewShareLink(expiresInDays)),
            cancellationToken)).ValueOrThrow();

    [McpServerTool(Name = "list_share_links", Title = "List share links", ReadOnly = true, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("Lists a todo list's share links, newest first, revoked and expired ones too.")]
    public static async Task<IReadOnlyList<ShareLinkDto>> ListAsync(
        IGetShareLinksQueryHandler handler,
        [Description("The list's id.")] Guid todoListId,
        CancellationToken cancellationToken = default) =>
        (await handler.HandleAsync(
            new GetShareLinksQuery(TodoListId.From(todoListId)),
            cancellationToken)).ValueOrThrow();

    [McpServerTool(Name = "revoke_share_link", Title = "Revoke a share link", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Stops a share link working, for good. It can't be undone; make a new link to share the list again.")]
    public static async Task<string> RevokeAsync(
        IRevokeShareLinkCommandHandler handler,
        [Description("The list's id.")] Guid todoListId,
        [Description("The link's id.")] Guid shareLinkId,
        CancellationToken cancellationToken = default)
    {
        (await handler.HandleAsync(
            new RevokeShareLinkCommand(TodoListId.From(todoListId), ShareLinkId.From(shareLinkId)),
            cancellationToken)).ThrowIfFailed();
        return "Revoked.";
    }

    [McpServerTool(Name = "get_shared_todo_list", Title = "Read a shared todo list", ReadOnly = true, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("Reads a todo list someone shared, from the token their share link ends with.")]
    public static async Task<SharedTodoListDto> GetSharedAsync(
        IGetSharedTodoListQueryHandler handler,
        [Description("The token the share link ends with.")] string token,
        CancellationToken cancellationToken = default) =>
        (await handler.HandleAsync(new GetSharedTodoListQuery(token), cancellationToken)).ValueOrThrow();
}
