namespace Hlibz.Stack.Api.Endpoints.TodoLists;

/// <summary>A todo list's version as an HTTP entity tag: <c>ETag</c> out, <c>If-Match</c> in.</summary>
internal static class EntityTags
{
    /// <summary>Writes a version as a strong entity tag.</summary>
    /// <param name="version">The list's version.</param>
    /// <returns>The quoted tag.</returns>
    public static string Of(string version) => $"\"{version}\"";

    /// <summary>Reads the version an <c>If-Match</c> header names: one tag, quoted or weak.</summary>
    /// <param name="ifMatch">The header; <see langword="null"/> when it wasn't sent.</param>
    /// <returns>The version; <see langword="null"/> without a header or for <c>*</c>, which any version matches.</returns>
    public static string? VersionIn(string? ifMatch)
    {
        string? tag = ifMatch?.Trim();
        if (string.IsNullOrEmpty(tag) || tag == "*")
        {
            return null;
        }

        if (tag.StartsWith("W/", StringComparison.Ordinal))
        {
            tag = tag[2..];
        }

        return tag.Trim('"');
    }
}
