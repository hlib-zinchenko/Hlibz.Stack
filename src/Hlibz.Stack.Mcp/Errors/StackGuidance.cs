using Hlibz.Results.Mcp;
using Hlibz.Stack.Application.UseCases.ShareLinks.GetSharedTodoList;
using Hlibz.Stack.Application.UseCases.ShareLinks.RevokeShareLink;
using Hlibz.Stack.Application.UseCases.TodoLists;
using Hlibz.Stack.Application.UseCases.TodoLists.AddTodoItem;
using Hlibz.Stack.Application.UseCases.TodoLists.CreateTodoList;
using Hlibz.Stack.Application.UseCases.TodoLists.ImportTodoList;
using Hlibz.Stack.Application.UseCases.TodoLists.RenameTodoList;
using Hlibz.Stack.Application.UseCases.Users;
using Hlibz.Stack.Application.UseCases.Users.ChangeUserRole;

namespace Hlibz.Stack.Mcp.Errors;

/// <summary>
/// The guidance for every error a tool can return: what the model should do next, with this
/// server's tool names. The error's message says what failed, for logs. Placeholders are the
/// error's details as MCP clients see them (camelCase). The host doesn't start while a tool's error
/// has none, or a template names a detail the error doesn't have.
/// </summary>
internal static class StackGuidance
{
    public static void Configure(ToolErrorOptions errors) => errors
        .Guide<TodoListNotFound>(
            "No todo list with id {todoListId} is visible to you: it doesn't exist, or it's another "
            + "user's. Call list_todo_lists to find the list's id.")
        .Guide<TodoItemNotFound>(
            "The list has no item with id {itemId}. Call get_todo_list to see its items and their ids.")
        .Guide<TodoListTitleTaken>(
            "The list's owner already has a todo list with this title (id {todoListId}). Use that list "
            + "(get_todo_list), or ask the user for another title.")
        .Guide<TodoListLimitReached>(
            "The user already has {maxTodoLists} todo lists, the most any plan allows. Ask the user which "
            + "list to delete (delete_todo_list), or add to one of their lists instead.")
        .Guide<PlanLimitReached>(
            "The user's Free plan allows {maxTodoLists} todo lists, and they have that many. Tell the user: "
            + "an admin can move them to the Pro plan (admin_change_user_plan), or they can delete a list "
            + "(delete_todo_list) or add to one they have. Retrying won't help.")
        .Guide<TodoListFull>(
            "The list already holds {maxItems} items, the most it can. Ask the user whether to remove "
            + "items (remove_todo_item, done ones first), or to put this one on another list.")
        .Guide<TodoListLocked>(
            "The list is locked (since {lockedAt}), so it can't change. Ask the user whether to unlock it "
            + "(unlock_todo_list), then retry; retrying while it's locked won't help.")
        .Guide<TodoListVersionMismatch>(
            "The list changed since the version you gave; it's at version {currentVersion} now. Call "
            + "get_todo_list to see what changed, check the rename still makes sense, and retry with "
            + "that version.")
        .Guide<TodoItemTitleTaken>(
            "The list already has this item (id {itemId}). Don't add it again; to change it, call "
            + "update_todo_item with that id.")
        .Guide<ShareLinkNotFound>(
            "The list has no share link with id {shareLinkId}. Call list_share_links to see its links and their ids.")
        .Guide<SharedTodoListNotFound>(
            "No todo list is shared with this token: it's mistyped, or the list was deleted. Check the "
            + "token with the user (the last part of the link); retrying the same one won't help.")
        .Guide<ShareLinkGone>(
            "This share link no longer works: its owner revoked it, or it expired (it ran until "
            + "{expiresAt}). Tell the user to ask the list's owner for a new link; retrying won't help.")
        .Guide<ImportSourceNotAllowed>(
            "Todo lists are imported only from https addresses on these hosts: {allowedHosts}. Ask the user "
            + "for such an address; retrying this one won't help.")
        .Guide<ImportSourceFailed>(
            "{url} answered with HTTP {statusCode}, not the checklist. Imports don't follow redirects, so "
            + "a 3xx means the checklist is elsewhere: ask the user for its final address. For a 5xx, "
            + "retry later.")
        .Guide<ImportSourceUnusable>(
            "{url} isn't a Markdown checklist this server can import: {problem} The format is a '# Title' "
            + "line, then '- [ ] item' or '- [x] item' lines, as the Api's export writes. "
            + "Ask the user to fix the file or give another address.")
        .Guide<ImportSourceTimedOut>(
            "{url} didn't answer in time. Retry later, or ask the user for another address.")
        .Guide<Unavailable>(
            "Something this tool needs can't be reached right now (for import_todo_list, the address's "
            + "host). Retry later; if it keeps failing, ask the user to check the address.")
        .Guide<UserNotFound>(
            "No user has id {userId}. Call admin_list_users to find the user's id.")
        .Guide<OwnRoleChange>(
            "Admins can't change their own role. Tell the user another admin has to do it; retrying won't help.")
        .Guide<ValidationFailed>(
            "Fix these arguments and call the tool again: {errors}")
        .Guide<ConcurrencyConflict>(
            "The data changed while this call saved it: someone else changed or deleted it. Get it "
            + "again (get_todo_list, admin_list_users), then retry if the change still makes sense.")
        .Guide<Forbidden>(
            "Only admins may do this. Tell the user; retrying won't help.")
        .Guide<Unauthorized>(
            "The access token no longer names a user. Ask the user to log in again (the Api's POST "
            + "api/auth/login) and update the token; retrying won't help.");
}
