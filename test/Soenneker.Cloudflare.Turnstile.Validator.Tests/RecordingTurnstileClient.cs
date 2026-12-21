using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Soenneker.Cloudflare.Turnstile.Client.Abstract;

namespace Soenneker.Cloudflare.Turnstile.Validator.Tests;

internal sealed class RecordingTurnstileClient : HttpMessageHandler, ITurnstileClient
{
    private readonly HttpClient _client;
    internal List<string> Bodies { get; } = [];

    internal RecordingTurnstileClient() => _client = new HttpClient(this, disposeHandler: false);

    public ValueTask<HttpClient> Get(CancellationToken cancellationToken = default) => new(_client);

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (request.Method != HttpMethod.Post || request.RequestUri?.AbsoluteUri != "https://challenges.cloudflare.com/turnstile/v0/siteverify")
            throw new System.InvalidOperationException("Unexpected verification endpoint.");

        Bodies.Add(await request.Content!.ReadAsStringAsync(cancellationToken));
        return new HttpResponseMessage(Bodies.Count == 1 ? HttpStatusCode.ServiceUnavailable : HttpStatusCode.OK)
        {
            Content = new StringContent("""{"success":true}""", System.Text.Encoding.UTF8, "application/json")
        };
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _client.Dispose();

        base.Dispose(disposing);
    }

    public ValueTask DisposeAsync()
    {
        Dispose();
        return ValueTask.CompletedTask;
    }
}
