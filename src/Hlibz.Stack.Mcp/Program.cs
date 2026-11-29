// The Hlibz stack's MCP host: the use cases the Api serves, as MCP tools.
// Run it and open http://localhost:5401/mcp-docs; connect a client to http://localhost:5401/mcp
// with the access token from the Api's POST api/auth/login.
using Hlibz.McpDocs.AspNetCore;
using Hlibz.Stack.Application;
using Hlibz.Stack.Application.Auth;
using Hlibz.Stack.Core.Entities;
using Hlibz.Stack.Infrastructure;
using Hlibz.Stack.Infrastructure.Auth;
using Hlibz.Stack.Infrastructure.Database;
using Hlibz.Stack.Mcp;
using Hlibz.Stack.Mcp.Errors;
using Hlibz.UseCases.Mcp;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddStackApplication()
    .AddStackInfrastructure(builder.Configuration)
    .AddHttpContextAccessor()
    .AddScoped<ICurrentUser, HttpCurrentUser>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => options.MapInboundClaims = false);
builder.Services
    .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>>((bearer, jwt) =>
        bearer.TokenValidationParameters = jwt.Value.CreateValidationParameters());
builder.Services.AddAuthorization();

// Stateless: every request stands alone, so each tool call runs in its own request's scope and
// reads its own access token.
builder.Services
    .AddMcpServer(options =>
    {
        options.ServerInfo = new() { Name = "hlibz-stack", Title = "Hlibz Stack", Version = "0.1.0" };
        options.ServerInstructions =
            "Todo lists. list_todo_lists first to find a list's id; admins also have the admin_ tools.";
    })
    .WithHttpTransport(options => options.Stateless = true)

    // Tools/, with schemas described as the Api's OpenAPI documents describe the same types
    // (Hlibz.UseCases.Mcp): ids as uuid strings, the DTOs' XML summaries, the use cases' rules
    // ([SingleLine]) on the tools' own parameters too. Each tool lists the errors of the use case
    // it runs: its error set, validation, and the filters' Unauthorized, Forbidden and
    // ConcurrencyConflict.
    .WithUseCaseTools(
        [typeof(Program).Assembly],
        tools => tools.IdValueTypeOf = static type => typeof(IEntityId).IsAssignableFrom(type) ? typeof(Guid) : null)

    // A failed tool says what to do next (Errors/StackGuidance.cs), and the errors, with that
    // guidance, are in each tool's _meta, which the docs page lists under Errors
    // (Hlibz.Results.Mcp). The host doesn't start while one has no guidance.
    .WithToolErrors(StackGuidance.Configure);

WebApplication app = builder.Build();
await StackDatabase.InitializeAsync(app.Services);

app.UseAuthentication();
app.UseAuthorization();

app.MapMcp("/mcp").RequireAuthorization();
app.MapMcpDocs("/mcp-docs", docs =>
{
    docs.Description =
        "Todo lists from any MCP client: the same use cases, rules and errors as the HTTP API.";
    docs.AuthHeader = "Authorization";
    docs.AuthHint = "Log in with the Api's `POST api/auth/login` (http://localhost:5400/api-docs).";
    docs.EnableTryIt();
});
app.MapGet("/", () => Results.Redirect("/mcp-docs/"));

await app.RunAsync();
