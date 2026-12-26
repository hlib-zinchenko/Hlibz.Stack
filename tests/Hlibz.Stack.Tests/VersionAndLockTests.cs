using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Hlibz.Stack.Tests;

/// <summary>
/// A list's version (its <c>ETag</c>) guards a rename sent with <c>If-Match</c>; a locked list
/// doesn't change until it's unlocked.
/// </summary>
public sealed class VersionAndLockTests(StackApiFactory factory) : IClassFixture<StackApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Get_AList_SendsItsVersionAsTheETag()
    {
        StackClient user = await StackClient.SignUpAsync(factory);
        string listId = await CreateListAsync(user, "Groceries");

        using HttpResponseMessage response = await user.Http.GetAsync($"api/todo-lists/{listId}", Ct);
        JsonElement list = await response.Content.ReadFromJsonAsync<JsonElement>(Ct);

        Assert.Equal($"\"{list.GetProperty("version").GetString()}\"", response.Headers.ETag?.Tag);
    }

    [Fact]
    public async Task Rename_IfMatchTheCurrentVersion_Succeeds()
    {
        StackClient user = await StackClient.SignUpAsync(factory);
        string listId = await CreateListAsync(user, "Groceries");
        string version = await VersionAsync(user, listId);

        (HttpStatusCode status, JsonElement renamed) = await RenameAsync(user, listId, "Food", $"\"{version}\"");

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.NotEqual(version, renamed.GetProperty("version").GetString());
    }

    [Fact]
    public async Task Rename_IfMatchAVersionChangedSince_IsPreconditionFailedWithTheCurrentOne()
    {
        StackClient user = await StackClient.SignUpAsync(factory);
        string listId = await CreateListAsync(user, "Groceries");
        string version = await VersionAsync(user, listId);
        await user.OkAsync(HttpMethod.Post, $"api/todo-lists/{listId}/items", new { title = "Milk" });
        string current = await VersionAsync(user, listId);

        (HttpStatusCode status, JsonElement body) = await RenameAsync(user, listId, "Food", $"\"{version}\"");

        Assert.Equal(HttpStatusCode.PreconditionFailed, status);
        Assert.Equal("stack_1015", body.GetProperty("code").GetString());
        Assert.Equal(current, body.GetProperty("details").GetProperty("current_version").GetString());
        Assert.NotEqual(version, current);
    }

    [Fact]
    public async Task Change_OfALockedList_IsLockedUntilItsUnlocked()
    {
        StackClient user = await StackClient.SignUpAsync(factory);
        string listId = await CreateListAsync(user, "Packing");
        JsonElement locked = await user.OkAsync(HttpMethod.Put, $"api/todo-lists/{listId}/lock");

        (HttpStatusCode addStatus, JsonElement addBody) = await user.SendAsync(
            HttpMethod.Post, $"api/todo-lists/{listId}/items", new { title = "Passport" });
        (HttpStatusCode deleteStatus, _) = await user.SendAsync(HttpMethod.Delete, $"api/todo-lists/{listId}");
        await user.OkAsync(HttpMethod.Delete, $"api/todo-lists/{listId}/lock");
        await user.OkAsync(HttpMethod.Post, $"api/todo-lists/{listId}/items", new { title = "Passport" });

        Assert.Equal(JsonValueKind.String, locked.GetProperty("locked_at").ValueKind);
        Assert.Equal(HttpStatusCode.Locked, addStatus);
        Assert.Equal("stack_1016", addBody.GetProperty("code").GetString());
        Assert.Equal(listId, addBody.GetProperty("details").GetProperty("todo_list_id").GetString());
        Assert.Equal(HttpStatusCode.Locked, deleteStatus);
    }

    [Fact]
    public async Task Read_OfALockedList_StillWorks()
    {
        StackClient user = await StackClient.SignUpAsync(factory);
        string listId = await CreateListAsync(user, "Packing");
        await user.OkAsync(HttpMethod.Put, $"api/todo-lists/{listId}/lock");

        JsonElement list = await user.OkAsync(HttpMethod.Get, $"api/todo-lists/{listId}");

        Assert.Equal(JsonValueKind.String, list.GetProperty("locked_at").ValueKind);
    }

    private static async Task<(HttpStatusCode Status, JsonElement Body)> RenameAsync(
        StackClient user,
        string listId,
        string title,
        string ifMatch)
    {
        using HttpRequestMessage request = new(HttpMethod.Put, $"api/todo-lists/{listId}");
        request.Content = JsonContent.Create(new { title });
        request.Headers.TryAddWithoutValidation("If-Match", ifMatch);
        using HttpResponseMessage response = await user.Http.SendAsync(request, Ct);
        return (response.StatusCode, await response.Content.ReadFromJsonAsync<JsonElement>(Ct));
    }

    private static async Task<string> VersionAsync(StackClient user, string listId) =>
        (await user.OkAsync(HttpMethod.Get, $"api/todo-lists/{listId}")).GetProperty("version").GetString()
        ?? throw new InvalidOperationException("No version.");

    private static async Task<string> CreateListAsync(StackClient client, string title) =>
        StackClient.Id(await client.OkAsync(HttpMethod.Post, "api/todo-lists", new { title }));
}
