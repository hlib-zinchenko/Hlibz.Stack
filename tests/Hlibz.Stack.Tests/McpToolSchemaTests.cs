using System.Net.Http.Json;
using System.Text.Json;

namespace Hlibz.Stack.Tests;

/// <summary>
/// The Mcp host's tool schemas: a tool returning a DTO has an output schema, described by the
/// DTOs' XML summaries (Hlibz.XmlDocs.AI) in the same words as the Api's OpenAPI documents, and a
/// parameter's custom rule (<c>[SingleLine]</c>) is in its input schema as it is in the documents.
/// </summary>
public sealed class McpToolSchemaTests(StackApiFactory api) : IClassFixture<StackApiFactory>
{
    [Fact]
    public async Task ToolsList_OutputSchema_IsDescribedBySummaries()
    {
        JsonElement tool = await ToolAsync("get_todo_list");

        JsonElement output = tool.GetProperty("outputSchema");
        Assert.Equal("A todo list with its items.", Description(output));
        JsonElement properties = output.GetProperty("properties");
        Assert.Equal("The list's title.", Description(properties.GetProperty("title")));
        Assert.Equal(
            "When the item was done; `null` while it's still to do.",
            Description(properties.GetProperty("items").GetProperty("items").GetProperty("properties").GetProperty("doneAt")));
    }

    [Fact]
    public async Task ToolsList_OutputSchemaId_IsDescribedUuid()
    {
        JsonElement tool = await ToolAsync("get_todo_list");

        JsonElement id = tool.GetProperty("outputSchema").GetProperty("properties").GetProperty("id");
        Assert.Equal("string", id.GetProperty("type").GetString());
        Assert.Equal("uuid", id.GetProperty("format").GetString());
        Assert.Equal("The list's id.", Description(id));
    }

    [Fact]
    public async Task ToolsList_PageFromPackage_IsDescribedByItsXmlFile()
    {
        JsonElement tool = await ToolAsync("list_todo_lists");

        JsonElement output = tool.GetProperty("outputSchema");
        Assert.Equal("One page of a list, with its PagedData.PagingMetadata.", Description(output));
        Assert.Equal("The items on the page.", Description(output.GetProperty("properties").GetProperty("data")));
    }

    [Fact]
    public async Task ToolsList_ParameterDescription_KeepsAttribute()
    {
        JsonElement tool = await ToolAsync("get_todo_list");

        Assert.Equal(
            "The list's id.",
            Description(tool.GetProperty("inputSchema").GetProperty("properties").GetProperty("todoListId")));
    }

    [Fact]
    public async Task ToolsList_ParameterWithACustomRule_HasItsPatternAndSentence()
    {
        JsonElement tool = await ToolAsync("add_todo_item");

        JsonElement title = tool.GetProperty("inputSchema").GetProperty("properties").GetProperty("title");
        Assert.Equal(SingleLineAttribute.Pattern, title.GetProperty("pattern").GetString());
        Assert.Equal("What's to be done, up to 200 characters.\n\n" + SingleLineAttribute.Text, Description(title));
    }

    [Fact]
    public async Task ToolsList_ToolReturningText_HasNoOutputSchema()
    {
        JsonElement tool = await ToolAsync("delete_todo_list");

        Assert.False(tool.TryGetProperty("outputSchema", out _));
    }

    private static string? Description(JsonElement schema) =>
        schema.TryGetProperty("description", out JsonElement description) ? description.GetString() : null;

    private async Task<JsonElement> ToolAsync(string name)
    {
        StackClient user = await StackClient.SignUpAsync(api);
        await using StackMcpFactory mcp = new(api.Database);
        using HttpClient http = mcp.CreateClient();
        using HttpRequestMessage request = new(HttpMethod.Post, "mcp")
        {
            Content = JsonContent.Create(new Dictionary<string, object> { ["jsonrpc"] = "2.0", ["id"] = 1, ["method"] = "tools/list", ["params"] = new { } }),
        };
        request.Headers.Authorization = user.Http.DefaultRequestHeaders.Authorization;
        request.Headers.Accept.ParseAdd("application/json");
        request.Headers.Accept.ParseAdd("text/event-stream");

        using HttpResponseMessage response = await http.SendAsync(request, TestContext.Current.CancellationToken);
        response.EnsureSuccessStatusCode();
        string body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        string data = body.Split('\n').First(line => line.StartsWith("data: ", StringComparison.Ordinal))["data: ".Length..];
        return JsonElement.Parse(data).GetProperty("result").GetProperty("tools").EnumerateArray()
            .Single(tool => tool.GetProperty("name").GetString() == name);
    }
}
