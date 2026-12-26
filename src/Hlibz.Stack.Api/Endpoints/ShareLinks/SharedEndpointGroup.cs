namespace Hlibz.Stack.Api.Endpoints.ShareLinks;

/// <summary>Todo lists read through their share links: anonymous, the token is the key.</summary>
internal sealed class SharedEndpointGroup : IEndpointGroup
{
    public string Prefix => "api/shared";

    public void Configure(RouteGroupBuilder group) => group.WithTags("Shared");
}
