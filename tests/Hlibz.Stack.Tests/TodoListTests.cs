using System.Net;
using System.Text.Json;

namespace Hlibz.Stack.Tests;

public sealed class TodoListTests(StackApiFactory factory) : IClassFixture<StackApiFactory>
{
    [Fact]
    public async Task List_WithAnItemDone_CountsItAndStampsTheList()
    {
        StackClient user = await StackClient.SignUpAsync(factory);
        string listId = await CreateListAsync(user, "Groceries");
        JsonElement item = await user.OkAsync(HttpMethod.Post, $"api/todo-lists/{listId}/items", new { title = "Milk" });
        await user.OkAsync(
            HttpMethod.Patch,
            $"api/todo-lists/{listId}/items/{item.GetProperty("id").GetString()}",
            new { is_done = true });

        JsonElement lists = await user.OkAsync(HttpMethod.Get, "api/todo-lists");

        JsonElement list = Assert.Single(lists.GetProperty("data").EnumerateArray());
        Assert.Equal(1, list.GetProperty("item_count").GetInt32());
        Assert.Equal(1, list.GetProperty("done_count").GetInt32());
        Assert.Equal(JsonValueKind.String, list.GetProperty("updated_at").ValueKind);
    }

    [Fact]
    public async Task List_OfAnotherUser_IsNotFound()
    {
        StackClient owner = await StackClient.SignUpAsync(factory);
        StackClient other = await StackClient.SignUpAsync(factory);
        string listId = await CreateListAsync(owner, "Mine");

        (HttpStatusCode status, JsonElement body) = await other.SendAsync(HttpMethod.Get, $"api/todo-lists/{listId}");

        Assert.Equal(HttpStatusCode.NotFound, status);
        Assert.Equal("stack_1003", body.GetProperty("code").GetString());
        Assert.Equal(listId, body.GetProperty("details").GetProperty("todo_list_id").GetString());
    }

    [Fact]
    public async Task Item_ThatIsNotOnTheList_IsNotFoundWithItsId()
    {
        StackClient user = await StackClient.SignUpAsync(factory);
        string listId = await CreateListAsync(user, "Groceries");
        string itemId = Guid.NewGuid().ToString();

        (HttpStatusCode status, JsonElement body) = await user.SendAsync(
            HttpMethod.Delete, $"api/todo-lists/{listId}/items/{itemId}");

        Assert.Equal(HttpStatusCode.NotFound, status);
        Assert.Equal("stack_1004", body.GetProperty("code").GetString());
        Assert.Equal(itemId, body.GetProperty("details").GetProperty("item_id").GetString());
    }

    [Fact]
    public async Task Register_WithATakenEmail_IsAConflict()
    {
        using HttpClient anonymous = factory.CreateClient();
        StackClient visitor = new(anonymous);

        (HttpStatusCode status, JsonElement body) = await visitor.SendAsync(
            HttpMethod.Post,
            "api/auth/register",
            new { email = StackClient.AdminEmail, name = "Again", password = StackClient.Password });

        Assert.Equal(HttpStatusCode.Conflict, status);
        Assert.Equal("stack_1001", body.GetProperty("code").GetString());
        Assert.False(body.TryGetProperty("details", out _));
    }

    [Fact]
    public async Task List_OfAnotherUser_IsManagedByAnAdmin()
    {
        StackClient owner = await StackClient.SignUpAsync(factory);
        StackClient admin = await StackClient.AdminAsync(factory);
        string listId = await CreateListAsync(owner, "Mine");
        string ownerId = StackClient.Id(await owner.OkAsync(HttpMethod.Get, "api/users/me"));

        JsonElement ownersLists = await admin.OkAsync(HttpMethod.Get, $"api/admin/users/{ownerId}/todo-lists");
        await admin.OkAsync(HttpMethod.Put, $"api/todo-lists/{listId}", new { title = "Renamed by an admin" });

        Assert.Equal(listId, Assert.Single(ownersLists.GetProperty("data").EnumerateArray()).GetProperty("id").GetString());
        JsonElement list = await owner.OkAsync(HttpMethod.Get, $"api/todo-lists/{listId}");
        Assert.Equal("Renamed by an admin", list.GetProperty("title").GetString());
    }

    [Fact]
    public async Task Create_WithABlankTitle_FailsValidationOnTitle()
    {
        StackClient user = await StackClient.SignUpAsync(factory);

        (HttpStatusCode status, JsonElement body) = await user.SendAsync(HttpMethod.Post, "api/todo-lists", new { title = " " });

        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.True(body.GetProperty("validation_errors").TryGetProperty("title", out _));
    }

    [Fact]
    public async Task AddItem_WithALineBreak_FailsValidationOnTheUseCasesPath()
    {
        StackClient user = await StackClient.SignUpAsync(factory);
        string listId = await CreateListAsync(user, "Groceries");

        (HttpStatusCode status, JsonElement body) = await user.SendAsync(
            HttpMethod.Post, $"api/todo-lists/{listId}/items", new { title = "Buy\nmilk" });

        // The body is { title }, but validation runs on the use case, AddTodoItemCommand(TodoListId, Item).
        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.Equal(
            "The Title field must be one line, with no line breaks.",
            body.GetProperty("validation_errors").GetProperty("item.title")[0].GetString());
    }

    [Fact]
    public async Task List_WithAnUnknownSort_FailsValidationOnSort()
    {
        StackClient user = await StackClient.SignUpAsync(factory);

        (HttpStatusCode status, JsonElement body) = await user.SendAsync(HttpMethod.Get, "api/todo-lists?sort=owner");

        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.Contains(
            "item_count",
            body.GetProperty("validation_errors").GetProperty("sort")[0].GetString(),
            StringComparison.Ordinal);
    }

    [Fact]
    public async Task ChangeRole_OfOneself_IsRejected()
    {
        StackClient admin = await StackClient.AdminAsync(factory);
        string adminId = StackClient.Id(await admin.OkAsync(HttpMethod.Get, "api/users/me"));

        (HttpStatusCode status, JsonElement body) = await admin.SendAsync(
            HttpMethod.Put, $"api/admin/users/{adminId}/role", new { role = "User" });

        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.Equal("stack_1006", body.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Export_WithItems_IsAMarkdownChecklist()
    {
        StackClient user = await StackClient.SignUpAsync(factory);
        string listId = await CreateListAsync(user, "Groceries");
        JsonElement milk = await user.OkAsync(HttpMethod.Post, $"api/todo-lists/{listId}/items", new { title = "Milk" });
        await user.OkAsync(HttpMethod.Post, $"api/todo-lists/{listId}/items", new { title = "Bread" });
        await user.OkAsync(HttpMethod.Patch, $"api/todo-lists/{listId}/items/{StackClient.Id(milk)}", new { is_done = true });

        using HttpResponseMessage response = await user.Http.GetAsync(
            $"api/todo-lists/{listId}/export", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/markdown", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(
            "# Groceries\n\n- [x] Milk\n- [ ] Bread\n",
            await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Export_OfAnotherUsersList_IsNotFoundAsJson()
    {
        StackClient owner = await StackClient.SignUpAsync(factory);
        StackClient other = await StackClient.SignUpAsync(factory);
        string listId = await CreateListAsync(owner, "Mine");

        (HttpStatusCode status, JsonElement body) = await other.SendAsync(HttpMethod.Get, $"api/todo-lists/{listId}/export");

        Assert.Equal(HttpStatusCode.NotFound, status);
        Assert.Equal("stack_1003", body.GetProperty("code").GetString());
        Assert.Equal(listId, body.GetProperty("details").GetProperty("todo_list_id").GetString());
    }

    [Fact]
    public async Task Create_WithATitleTheUserHas_IsAConflictNamingTheList()
    {
        StackClient user = await StackClient.SignUpAsync(factory);
        string listId = await CreateListAsync(user, "Groceries");

        (HttpStatusCode status, JsonElement body) = await user.SendAsync(
            HttpMethod.Post, "api/todo-lists", new { title = " groceries " });

        Assert.Equal(HttpStatusCode.Conflict, status);
        Assert.Equal("stack_1007", body.GetProperty("code").GetString());
        Assert.Equal(listId, body.GetProperty("details").GetProperty("todo_list_id").GetString());
    }

    [Fact]
    public async Task Rename_ToItsOwnTitleInOtherCase_Succeeds()
    {
        StackClient user = await StackClient.SignUpAsync(factory);
        string listId = await CreateListAsync(user, "Groceries");

        JsonElement list = await user.OkAsync(HttpMethod.Put, $"api/todo-lists/{listId}", new { title = "GROCERIES" });

        Assert.Equal("GROCERIES", list.GetProperty("title").GetString());
    }

    [Fact]
    public async Task Create_BeyondTheFreePlan_IsPaymentRequiredWithTheLimit()
    {
        StackClient user = await StackClient.SignUpAsync(factory);
        for (int i = 1; i <= 3; i++)
        {
            await CreateListAsync(user, $"List {i}");
        }

        (HttpStatusCode status, JsonElement body) = await user.SendAsync(
            HttpMethod.Post, "api/todo-lists", new { title = "One too many" });

        Assert.Equal(HttpStatusCode.PaymentRequired, status);
        Assert.Equal("stack_1011", body.GetProperty("code").GetString());
        Assert.Equal(3, body.GetProperty("details").GetProperty("max_todo_lists").GetInt32());
    }

    [Fact]
    public async Task ChangePlan_ToPro_LiftsTheFreePlansLimit()
    {
        StackClient user = await StackClient.SignUpAsync(factory);
        StackClient admin = await StackClient.AdminAsync(factory);
        for (int i = 1; i <= 3; i++)
        {
            await CreateListAsync(user, $"List {i}");
        }

        JsonElement changed = await UpgradeAsync(admin, user);
        await CreateListAsync(user, "List 4");

        Assert.Equal("Pro", changed.GetProperty("plan").GetString());
    }

    [Fact]
    public async Task ChangePlan_AsAUser_IsForbidden()
    {
        StackClient user = await StackClient.SignUpAsync(factory);
        string userId = StackClient.Id(await user.OkAsync(HttpMethod.Get, "api/users/me"));

        (HttpStatusCode status, JsonElement body) = await user.SendAsync(
            HttpMethod.Put, $"api/admin/users/{userId}/plan", new { plan = "Pro" });

        Assert.Equal(HttpStatusCode.Forbidden, status);
        Assert.Equal("forbidden", body.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Create_BeyondTheLimit_IsAConflictWithTheLimit()
    {
        StackClient user = await StackClient.SignUpAsync(factory);
        await UpgradeAsync(await StackClient.AdminAsync(factory), user);
        for (int i = 1; i <= 10; i++)
        {
            await CreateListAsync(user, $"List {i}");
        }

        (HttpStatusCode status, JsonElement body) = await user.SendAsync(
            HttpMethod.Post, "api/todo-lists", new { title = "One too many" });

        Assert.Equal(HttpStatusCode.Conflict, status);
        Assert.Equal("stack_1008", body.GetProperty("code").GetString());
        Assert.Equal(10, body.GetProperty("details").GetProperty("max_todo_lists").GetInt32());
    }

    [Fact]
    public async Task AddItem_ToAFullList_IsAConflictWithTheLimit()
    {
        StackClient user = await StackClient.SignUpAsync(factory);
        string listId = await CreateListAsync(user, "Long");
        for (int i = 1; i <= 20; i++)
        {
            await user.OkAsync(HttpMethod.Post, $"api/todo-lists/{listId}/items", new { title = $"Item {i}" });
        }

        (HttpStatusCode status, JsonElement body) = await user.SendAsync(
            HttpMethod.Post, $"api/todo-lists/{listId}/items", new { title = "One too many" });

        Assert.Equal(HttpStatusCode.Conflict, status);
        Assert.Equal("stack_1009", body.GetProperty("code").GetString());
        Assert.Equal(20, body.GetProperty("details").GetProperty("max_items").GetInt32());
    }

    [Fact]
    public async Task RenameItem_ToAnotherItemsTitle_IsAConflictNamingTheItem()
    {
        StackClient user = await StackClient.SignUpAsync(factory);
        string listId = await CreateListAsync(user, "Groceries");
        string milkId = StackClient.Id(await user.OkAsync(HttpMethod.Post, $"api/todo-lists/{listId}/items", new { title = "Milk" }));
        string breadId = StackClient.Id(await user.OkAsync(HttpMethod.Post, $"api/todo-lists/{listId}/items", new { title = "Bread" }));

        (HttpStatusCode status, JsonElement body) = await user.SendAsync(
            HttpMethod.Patch, $"api/todo-lists/{listId}/items/{breadId}", new { title = "milk" });

        Assert.Equal(HttpStatusCode.Conflict, status);
        Assert.Equal("stack_1010", body.GetProperty("code").GetString());
        Assert.Equal(milkId, body.GetProperty("details").GetProperty("item_id").GetString());
    }

    private static async Task<JsonElement> UpgradeAsync(StackClient admin, StackClient user)
    {
        string userId = StackClient.Id(await user.OkAsync(HttpMethod.Get, "api/users/me"));
        return await admin.OkAsync(HttpMethod.Put, $"api/admin/users/{userId}/plan", new { plan = "Pro" });
    }

    private static async Task<string> CreateListAsync(StackClient client, string title) =>
        StackClient.Id(await client.OkAsync(HttpMethod.Post, "api/todo-lists", new { title }));
}
