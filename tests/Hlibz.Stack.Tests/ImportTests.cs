using System.Net;
using System.Text.Json;

namespace Hlibz.Stack.Tests;

/// <summary>
/// Importing a list from an address: the source's failures come back as the dependency statuses,
/// 502 for an error or unusable content, 504 for no answer in time, 503 for no answer at all.
/// </summary>
public sealed class ImportTests(StackApiFactory factory) : IClassFixture<StackApiFactory>
{
    [Fact]
    public async Task Import_OfAChecklist_CreatesTheListWithItsItems()
    {
        StackClient user = await StackClient.SignUpAsync(factory);

        JsonElement list = await user.OkAsync(HttpMethod.Post, "api/todo-lists/import", new { url = Url("groceries.md") });

        Assert.Equal("Groceries", list.GetProperty("title").GetString());
        JsonElement[] items = [.. list.GetProperty("items").EnumerateArray()];
        Assert.Equal(["Milk", "Bread"], items.Select(item => item.GetProperty("title").GetString()));
        Assert.Equal([false, true], items.Select(item => item.GetProperty("is_done").GetBoolean()));
    }

    [Theory]
    [InlineData("https://elsewhere.example.test/groceries.md")]
    [InlineData("http://lists.example.test/groceries.md")]
    public async Task Import_FromAnAddressNotAllowed_IsRejectedWithTheAllowedHosts(string url)
    {
        StackClient user = await StackClient.SignUpAsync(factory);

        (HttpStatusCode status, JsonElement body) = await ImportAsync(user, url);

        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.Equal("stack_1017", body.GetProperty("code").GetString());
        Assert.Equal(
            FakeChecklistHost.Host,
            Assert.Single(body.GetProperty("details").GetProperty("allowed_hosts").EnumerateArray()).GetString());
    }

    [Theory]
    [InlineData("missing.md", 404)]
    [InlineData("moved.md", 302)]
    public async Task Import_OfAnAddressAnsweringWithAnError_IsBadGatewayWithItsStatus(string path, int expected)
    {
        StackClient user = await StackClient.SignUpAsync(factory);

        (HttpStatusCode status, JsonElement body) = await ImportAsync(user, Url(path));

        Assert.Equal(HttpStatusCode.BadGateway, status);
        Assert.Equal("stack_1018", body.GetProperty("code").GetString());
        Assert.Equal(expected, body.GetProperty("details").GetProperty("status_code").GetInt32());
    }

    [Theory]
    [InlineData("notes.txt")]
    [InlineData("image.png")]
    public async Task Import_OfSomethingThatIsntAChecklist_IsBadGatewaySayingWhy(string path)
    {
        StackClient user = await StackClient.SignUpAsync(factory);

        (HttpStatusCode status, JsonElement body) = await ImportAsync(user, Url(path));

        Assert.Equal(HttpStatusCode.BadGateway, status);
        Assert.Equal("stack_1019", body.GetProperty("code").GetString());
        Assert.False(string.IsNullOrEmpty(body.GetProperty("details").GetProperty("problem").GetString()));
    }

    [Fact]
    public async Task Import_FromASourceThatDoesntAnswerInTime_IsGatewayTimeout()
    {
        StackClient user = await StackClient.SignUpAsync(factory);

        (HttpStatusCode status, JsonElement body) = await ImportAsync(user, Url("slow.md"));

        Assert.Equal(HttpStatusCode.GatewayTimeout, status);
        Assert.Equal("stack_1020", body.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Import_FromAHostThatCantBeReached_IsUnavailable()
    {
        StackClient user = await StackClient.SignUpAsync(factory);

        (HttpStatusCode status, JsonElement body) = await ImportAsync(user, Url("down.md"));

        Assert.Equal(HttpStatusCode.ServiceUnavailable, status);
        Assert.Equal("unavailable", body.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Import_OfMoreItemsThanAListHolds_IsAConflictWithTheLimit()
    {
        StackClient user = await StackClient.SignUpAsync(factory);

        (HttpStatusCode status, JsonElement body) = await ImportAsync(user, Url("long.md"));

        Assert.Equal(HttpStatusCode.Conflict, status);
        Assert.Equal("stack_1009", body.GetProperty("code").GetString());
    }

    private static string Url(string path) => $"https://{FakeChecklistHost.Host}/{path}";

    private static Task<(HttpStatusCode Status, JsonElement Body)> ImportAsync(StackClient user, string url) =>
        user.SendAsync(HttpMethod.Post, "api/todo-lists/import", new { url });
}
