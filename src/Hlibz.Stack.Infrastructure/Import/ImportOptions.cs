namespace Hlibz.Stack.Infrastructure.Import;

/// <summary>Where todo lists may be imported from, and how long a fetch may take (section <c>Import</c>).</summary>
public sealed class ImportOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "Import";

    /// <summary>
    /// Gets the hosts imports may come from, compared ignoring case; none by default, so nothing
    /// is fetched until a host is allowed.
    /// </summary>
    public IList<string> AllowedHosts { get; } = [];

    /// <summary>Gets or sets how long a fetch may take, reading the body included. Defaults to 10 seconds.</summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(10);

    /// <summary>Gets or sets the largest checklist, in bytes. Defaults to 64 KiB.</summary>
    public int MaxBytes { get; set; } = 64 * 1024;
}
