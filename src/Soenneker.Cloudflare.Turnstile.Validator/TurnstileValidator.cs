using System.Threading;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Soenneker.Cloudflare.Turnstile.Client.Abstract;
using Soenneker.Cloudflare.Turnstile.Validator.Abstract;
using Soenneker.Cloudflare.Turnstile.Validator.Requests;
using Soenneker.Cloudflare.Turnstile.Validator.Responses;
using Soenneker.Extensions.Configuration;
using Soenneker.Extensions.HttpClient;
using Soenneker.Extensions.Object;
using System;
using Soenneker.Extensions.ValueTask;

namespace Soenneker.Cloudflare.Turnstile.Validator;

/// <inheritdoc cref="ITurnstileValidator" />
public sealed class TurnstileValidator : Validators.Validator.Validator, ITurnstileValidator
{
    private static readonly Uri _endpoint = new("https://challenges.cloudflare.com/turnstile/v0/siteverify");

    private readonly ITurnstileClient _turnstileClient;

    private readonly string _secret;

    public TurnstileValidator(ILogger<TurnstileValidator> logger, ITurnstileClient turnstileClient, IConfiguration configuration) : base(logger)
    {
        _turnstileClient = turnstileClient;
        _secret = configuration.GetStringStrict("Cloudflare:Turnstile:Secret");
    }

    public async ValueTask<bool> Validate(string token, string? remoteIp = null, CancellationToken cancellationToken = default)
    {
        TurnstileValidationResponse? response = await GetResponse(token, remoteIp, cancellationToken).NoSync();

        return response is { Success: true };
    }

    public async ValueTask<TurnstileValidationResponse?> GetResponse(string token, string? remoteIp = null, CancellationToken cancellationToken = default)
    {
        HttpClient client = await _turnstileClient.Get(cancellationToken).NoSync();

        var request = new TurnstileVerificationPayload(_secret, token, remoteIp, Guid.NewGuid());

        using var message = new HttpRequestMessage(HttpMethod.Post, _endpoint);
        message.Content = request.ToHttpContent(TurnstileJsonContext.Default.TurnstileVerificationPayload);

        return await client.SendToTypeWithRetry(TurnstileJsonContext.Default.TurnstileValidationResponse, message, 2, Logger,
            TimeSpan.FromSeconds(1), true, cancellationToken).NoSync();
    }
}
