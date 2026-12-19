using System.Net;
using System.Text.Json;

using Hlibz.Stack.Core.TodoLists;
using Hlibz.Stack.Infrastructure.Database;

using Microsoft.Extensions.DependencyInjection;

namespace Hlibz.Stack.Tests;

/// <summary>Share links: anyone reads a list through one until it expires or is revoked, then it's gone.</summary>
public sealed class ShareLinkTests(StackApiFactory factory) : IClassFixture<StackApiFactory>
{
    [Fact]
    public async Task Shared_WithAWorkingLink_ShowsTheListToAnyone()
    {
        StackClient owner = await StackClient.SignUpAsync(factory);
        string listId = await CreateListAsync(owner, "Packing");
        await owner.OkAsync(HttpMethod.Post, $"api/todo-lists/{listId}/items", new { title = "Passport" });
        JsonElement link = await owner.OkAsync(
            HttpMethod.Post, $"api/todo-lists/{listId}/share-links", new { expires_in_days = 7 });

        (HttpStatusCode status, JsonElement shared) = await Anonymous().SendAsync(
            HttpMethod.Get, $"api/shared/{link.GetProperty("token").GetString()}");

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal("Packing", shared.GetProperty("title").GetString());
        Assert.Equal("Passport", Assert.Single(shared.GetProperty("items").EnumerateArray()).GetProperty("title").GetString());
        Assert.False(shared.TryGetProperty("owner_id", out _));
    }

    [Fact]
    public async Task Shared_AfterTheOwnerRevokedIt_IsGone()
    {
        StackClient owner = await StackClient.SignUpAsync(factory);
        string listId = await CreateListAsync(owner, "Packing");
        JsonElement link = await owner.OkAsync(
            HttpMethod.Post, $"api/todo-lists/{listId}/share-links", new { expires_in_days = 7 });
        await owner.OkAsync(HttpMethod.Delete, $"api/todo-lists/{listId}/share-links/{StackClient.Id(link)}");

        (HttpStatusCode status, JsonElement body) = await Anonymous().SendAsync(
            HttpMethod.Get, $"api/shared/{link.GetProperty("token").GetString()}");

        Assert.Equal(HttpStatusCode.Gone, status);
        Assert.Equal("stack_1014", body.GetProperty("code").GetString());
        Assert.Equal(JsonValueKind.String, body.GetProperty("details").GetProperty("revoked_at").ValueKind);
    }

    [Fact]
    public async Task Shared_AfterItExpired_IsGone()
    {
        StackClient owner = await StackClient.SignUpAsync(factory);
        string listId = await CreateListAsync(owner, "Packing");
        ShareLink expired = ShareLink.Create(TodoListId.From(Guid.Parse(listId)), DateTimeOffset.UtcNow.AddMinutes(-1));
        await using (AsyncServiceScope scope = factory.Services.CreateAsyncScope())
        {
            StackDbContext db = scope.ServiceProvider.GetRequiredService<StackDbContext>();
            db.ShareLinks.Add(expired);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        (HttpStatusCode status, JsonElement body) = await Anonymous().SendAsync(HttpMethod.Get, $"api/shared/{expired.Token}");

        Assert.Equal(HttpStatusCode.Gone, status);
        Assert.Equal("stack_1014", body.GetProperty("code").GetString());
        Assert.Equal(JsonValueKind.Null, body.GetProperty("details").GetProperty("revoked_at").ValueKind);
    }

    [Fact]
    public async Task Shared_WithAnUnknownToken_IsNotFound()
    {
        (HttpStatusCode status, JsonElement body) = await Anonymous().SendAsync(HttpMethod.Get, "api/shared/no-such-token");

        Assert.Equal(HttpStatusCode.NotFound, status);
        Assert.Equal("stack_1013", body.GetProperty("code").GetString());
    }

    [Fact]
    public async Task ShareLinks_OfAList_AreListedRevokedOnesToo()
    {
        StackClient owner = await StackClient.SignUpAsync(factory);
        string listId = await CreateListAsync(owner, "Packing");
        JsonElement first = await owner.OkAsync(
            HttpMethod.Post, $"api/todo-lists/{listId}/share-links", new { expires_in_days = 1 });
        await owner.OkAsync(HttpMethod.Post, $"api/todo-lists/{listId}/share-links", new { expires_in_days = 30 });
        await owner.OkAsync(HttpMethod.Delete, $"api/todo-lists/{listId}/share-links/{StackClient.Id(first)}");

        JsonElement links = await owner.OkAsync(HttpMethod.Get, $"api/todo-lists/{listId}/share-links");

        Assert.Equal(2, links.GetArrayLength());
        Assert.Single(links.EnumerateArray(), link => link.GetProperty("revoked_at").ValueKind == JsonValueKind.String);
    }

    [Fact]
    public async Task Revoke_AnotherListsLink_IsNotFound()
    {
        StackClient owner = await StackClient.SignUpAsync(factory);
        string listId = await CreateListAsync(owner, "Packing");
        string otherListId = await CreateListAsync(owner, "Groceries");
        JsonElement link = await owner.OkAsync(
            HttpMethod.Post, $"api/todo-lists/{listId}/share-links", new { expires_in_days = 7 });

        (HttpStatusCode status, JsonElement body) = await owner.SendAsync(
            HttpMethod.Delete, $"api/todo-lists/{otherListId}/share-links/{StackClient.Id(link)}");

        Assert.Equal(HttpStatusCode.NotFound, status);
        Assert.Equal("stack_1012", body.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Create_ForLongerThanAMonth_FailsValidation()
    {
        StackClient owner = await StackClient.SignUpAsync(factory);
        string listId = await CreateListAsync(owner, "Packing");

        (HttpStatusCode status, JsonElement body) = await owner.SendAsync(
            HttpMethod.Post, $"api/todo-lists/{listId}/share-links", new { expires_in_days = 31 });

        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.True(body.GetProperty("validation_errors").TryGetProperty("link.expires_in_days", out _));
    }

    private static async Task<string> CreateListAsync(StackClient client, string title) =>
        StackClient.Id(await client.OkAsync(HttpMethod.Post, "api/todo-lists", new { title }));

    private StackClient Anonymous() => new(factory.CreateClient());
}
