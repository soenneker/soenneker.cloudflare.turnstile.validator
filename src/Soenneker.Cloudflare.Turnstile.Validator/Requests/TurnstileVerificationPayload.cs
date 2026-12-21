using System;
using System.Text.Json.Serialization;

namespace Soenneker.Cloudflare.Turnstile.Validator.Requests;

internal readonly record struct TurnstileVerificationPayload(
    [property: JsonPropertyName("secret")] string Secret,
    [property: JsonPropertyName("response")] string Response,
    [property: JsonPropertyName("remoteip")] string? RemoteIp,
    [property: JsonPropertyName("idempotency_key")] Guid IdempotencyKey);
