using System.Net.Http.Headers;
using System.Text;

using Hlibz.Results;
using Hlibz.Stack.Application.UseCases.TodoLists.ImportTodoList;

using Microsoft.Extensions.Options;

namespace Hlibz.Stack.Infrastructure.Import;

/// <summary>
/// Fetches a checklist over HTTPS from an allowed host. Redirects aren't followed (the client's
/// handler is set up so), since one could lead off the allowed hosts. The answers map to the
/// dependency statuses: an HTTP error or unusable content is <c>502</c>, no answer in time
/// <c>504</c>, and a host that can't be reached at all the ambient <see cref="Unavailable"/>, <c>503</c>.
/// </summary>
/// <param name="http">The client, named <see cref="ClientName"/>.</param>
/// <param name="options">The allowed hosts and limits.</param>
internal sealed class HttpChecklistSource(HttpClient http, IOptions<ImportOptions> options) : IChecklistSource
{
    /// <summary>The name of the HTTP client, whose primary handler doesn't follow redirects.</summary>
    public const string ClientName = "checklist-source";

    public async Task<Result<string, FetchChecklistError>> FetchAsync(string url, CancellationToken cancellationToken)
    {
        ImportOptions import = options.Value;
        if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? address)
            || address.Scheme != Uri.UriSchemeHttps
            || !import.AllowedHosts.Contains(address.Host, StringComparer.OrdinalIgnoreCase))
        {
            return new ImportSourceNotAllowed(url, [.. import.AllowedHosts]);
        }

        using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(import.Timeout);
        try
        {
            using HttpResponseMessage response = await http.GetAsync(
                address, HttpCompletionOption.ResponseHeadersRead, timeout.Token);
            if (!response.IsSuccessStatusCode)
            {
                return new ImportSourceFailed(url, (int)response.StatusCode);
            }

            if (response.Content.Headers.ContentType is { MediaType: { } mediaType }
                && !mediaType.StartsWith("text/", StringComparison.OrdinalIgnoreCase))
            {
                return new ImportSourceUnusable(url, $"It's {mediaType}, not text.");
            }

            return await ReadAsync(url, response.Content, import.MaxBytes, timeout.Token);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return new ImportSourceTimedOut(url);
        }
        catch (HttpRequestException)
        {
            // No answer at all: the name doesn't resolve, the connection is refused, TLS fails.
            return new Unavailable();
        }
    }

    private static async Task<Result<string, FetchChecklistError>> ReadAsync(
        string url,
        HttpContent content,
        int maxBytes,
        CancellationToken cancellationToken)
    {
        await using Stream body = await content.ReadAsStreamAsync(cancellationToken);
        byte[] buffer = new byte[maxBytes + 1];
        int read = 0;
        int last;
        while (read < buffer.Length
            && (last = await body.ReadAsync(buffer.AsMemory(read), cancellationToken)) > 0)
        {
            read += last;
        }

        if (read > maxBytes)
        {
            return new ImportSourceUnusable(url, $"It's larger than {maxBytes / 1024} KiB.");
        }

        Encoding encoding = Encoding.UTF8;
        if (content.Headers.ContentType is MediaTypeHeaderValue { CharSet: { Length: > 0 } charSet })
        {
            try
            {
                encoding = Encoding.GetEncoding(charSet.Trim('"'));
            }
            catch (ArgumentException)
            {
                return new ImportSourceUnusable(url, $"Its charset, {charSet}, isn't one this server reads.");
            }
        }

        return encoding.GetString(buffer, 0, read);
    }
}
