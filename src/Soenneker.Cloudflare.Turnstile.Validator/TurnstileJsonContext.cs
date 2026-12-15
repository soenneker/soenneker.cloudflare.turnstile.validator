using System.Text.Json;
using System.Text.Json.Serialization;
using Soenneker.Cloudflare.Turnstile.Validator.Requests;
using Soenneker.Cloudflare.Turnstile.Validator.Responses;

namespace Soenneker.Cloudflare.Turnstile.Validator;

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, GenerationMode = JsonSourceGenerationMode.Metadata,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull, ReadCommentHandling = JsonCommentHandling.Skip, UseStringEnumConverter = true)]
[JsonSerializable(typeof(TurnstileValidationRequest))]
[JsonSerializable(typeof(TurnstileValidationResponse))]
internal partial class TurnstileJsonContext : JsonSerializerContext
{
}
