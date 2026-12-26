using System.Net;
using System.Text;

namespace Hlibz.Stack.Tests;

/// <summary>
/// Stands in for the internet behind imports: <see cref="Host"/> answers each path one way (a
/// checklist, an error, a redirect, silence, a refused connection), wherever the request goes.
/// </summary>
public sealed class FakeChecklistHost : HttpMessageHandler
{
    /// <summary>The host the tests allow imports from.</summary>
    public const string Host = "lists.example.test";

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        switch (request.RequestUri?.AbsolutePath)
        {
            case "/groceries.md":
                return Text("# Groceries\n\n- [ ] Milk\n- [x] Bread\n", "text/markdown");
            case "/notes.txt":
                return Text("Some notes, no title.\n", "text/plain");
            case "/long.md":
                return Text(
                    "# Long\n" + string.Concat(Enumerable.Range(1, 25).Select(i => $"- [ ] Item {i}\n")),
                    "text/markdown");
            case "/image.png":
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent([0x89, 0x50, 0x4E, 0x47])
                    {
                        Headers = { ContentType = new("image/png") },
                    },
                };
            case "/moved.md":
                return new HttpResponseMessage(HttpStatusCode.Found)
                {
                    Headers = { Location = new Uri("http://169.254.169.254/latest/meta-data") },
                };
            case "/slow.md":
                await Task.Delay(Timeout.Infinite, cancellationToken);
                throw new InvalidOperationException("Unreachable: the delay only ends cancelled.");
            case "/down.md":
                throw new HttpRequestException("Connection refused.");
            default:
                return new HttpResponseMessage(HttpStatusCode.NotFound);
        }
    }

    private static HttpResponseMessage Text(string text, string mediaType) =>
        new(HttpStatusCode.OK) { Content = new StringContent(text, Encoding.UTF8, mediaType) };
}
