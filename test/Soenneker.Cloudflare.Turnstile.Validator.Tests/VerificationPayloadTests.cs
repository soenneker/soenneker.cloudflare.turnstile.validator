using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace Soenneker.Cloudflare.Turnstile.Validator.Tests;

public sealed class VerificationPayloadTests
{
    [Test]
    public async Task Retry_reuses_the_idempotency_key_only_within_one_validation(CancellationToken cancellationToken)
    {
        using var client = new RecordingTurnstileClient();
        var config = new ConfigurationManager();
        config["Cloudflare:Turnstile:Secret"] = "test";
        var validator = new TurnstileValidator(NullLogger<TurnstileValidator>.Instance, client, config);

        if (!await validator.Validate("token", cancellationToken: cancellationToken) ||
            !await validator.Validate("token", "::1", cancellationToken))
            throw new InvalidOperationException("Expected successful verification.");

        if (client.Bodies.Count != 3 || client.Bodies[0] != client.Bodies[1])
            throw new InvalidOperationException("A retry must resend the same verification payload.");

        using var first = JsonDocument.Parse(client.Bodies[0]);
        using var second = JsonDocument.Parse(client.Bodies[2]);
        JsonElement a = first.RootElement;
        JsonElement b = second.RootElement;
        if (a.GetProperty("secret").GetString() != "test" || a.GetProperty("response").GetString() != "token" ||
            a.TryGetProperty("remoteip", out _) || b.GetProperty("remoteip").GetString() != "::1" ||
            a.GetProperty("idempotency_key").GetGuid() == b.GetProperty("idempotency_key").GetGuid())
            throw new InvalidOperationException("Unexpected verification payload.");
    }
}
