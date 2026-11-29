using System.Reflection;
using System.Text.Json.Nodes;

using Hlibz.Stack.Core.Entities;
using Hlibz.XmlDocs;

using Microsoft.Extensions.AI;

namespace Hlibz.Stack.Mcp;

/// <summary>
/// Registers the tools under <c>Tools/</c> as <c>WithToolsFromAssembly</c> would, but with schemas
/// described by the DTOs' XML summaries (Hlibz.XmlDocs.AI), in the same words as the Api's OpenAPI
/// documents: <c>WithToolsFromAssembly</c> takes no schema options.
/// </summary>
internal static class StackTools
{
    /// <summary>
    /// Gets the schema options of every tool: a strongly-typed id is the <c>uuid</c> string its JSON
    /// converter writes (Microsoft.Extensions.AI can't see through the converter, so it would be
    /// <c>true</c>, anything), and a property or type without a <c>[Description]</c> is described by
    /// its <c>&lt;summary&gt;</c>, without StyleCop's "Gets". The id transform runs first, so the id
    /// gets its property's summary too.
    /// </summary>
    public static AIJsonSchemaCreateOptions SchemaCreateOptions { get; } =
        new AIJsonSchemaCreateOptions { TransformSchemaNode = IdAsUuid }.WithXmlDocumentation();

    /// <summary>
    /// Registers each static <c>[McpServerTool]</c> method of a <c>[McpServerToolType]</c> class,
    /// with its parameters' rules (<c>[SingleLine]</c>) in its input schema
    /// (<see cref="DescribedRuleSchemas"/>).
    /// </summary>
    /// <param name="builder">The MCP server builder.</param>
    /// <returns>The builder, for chaining.</returns>
    public static IMcpServerBuilder WithStackTools(this IMcpServerBuilder builder)
    {
        IEnumerable<MethodInfo> methods = typeof(StackTools).Assembly.GetTypes()
            .Where(type => type.IsDefined(typeof(McpServerToolTypeAttribute), inherit: false))
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(method => method.IsDefined(typeof(McpServerToolAttribute), inherit: false));
        foreach (MethodInfo method in methods)
        {
            builder.Services.AddSingleton(services => DescribedRuleSchemas.Describe(
                McpServerTool.Create(
                    method,
                    target: null,
                    new McpServerToolCreateOptions { Services = services, SchemaCreateOptions = SchemaCreateOptions }),
                method));
        }

        return builder;
    }

    private static JsonNode IdAsUuid(AIJsonSchemaCreateContext context, JsonNode node)
    {
        Type type = context.TypeInfo.Type;
        Type? underlying = Nullable.GetUnderlyingType(type);
        if (!(underlying ?? type).IsAssignableTo(typeof(IEntityId)))
        {
            return node;
        }

        JsonNode uuidType = underlying is null ? "string" : new JsonArray("string", "null");
        return new JsonObject { ["type"] = uuidType, ["format"] = "uuid" };
    }
}
