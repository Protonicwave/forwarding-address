using Yarp.ReverseProxy.Forwarder;

namespace Aldermouth.Web;

/// <summary>Answers a request with the old PHP site's page, under the address the visitor asked for.</summary>
public sealed class OldSiteForwarder(IHttpForwarder forwarder, IConfiguration configuration) : IDisposable
{
    private readonly string address = configuration["OldSite"]!;

    // Redirects, cookies and compression are the visitor's browser's business, so they pass through untouched.
    private readonly HttpMessageInvoker client = new(new SocketsHttpHandler
    {
        AllowAutoRedirect = false,
        UseCookies = false,
        UseProxy = false,
    });

    /// <summary>If the old site does not answer, this leaves an empty 502 and Program.cs shows OldSiteDown instead.</summary>
    public async Task AnswerAsync(HttpContext context) =>
        await forwarder.SendAsync(context, address, client);

    public void Dispose() => client.Dispose();
}
