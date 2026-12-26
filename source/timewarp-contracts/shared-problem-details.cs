#region Purpose
// RFC 7807 problem-details type usable by contracts and the WASM client.
#endregion

#region Design
// Lives in this assembly so CLI and MCP hosts share it without referencing foundation HTTP types.
// Namespace stays TimeWarp.Foundation.Types: TypeForwardedTo in TimeWarp.Foundation.Contracts
// preserves that identity for callers already compiled against the foundation package.
// Duplicates Microsoft.AspNetCore.Mvc.ProblemDetails because contracts must not reference
// ASP.NET Core: this assembly is shared with the browser client.
// Handlers return OneOf<TSuccess, SharedProblemDetails>, so this package carries OneOf
// for consumers. Roslynk gets OneOf only through this reference.
// Serialization attributes mirror the framework type exactly (names, property order, null omission,
// extension-data catch-all) so payloads written by server ProblemDetails deserialize here
// losslessly — the "errors" dictionary of validation responses lands in Extensions.
#endregion

namespace TimeWarp.Foundation.Types;

public sealed class SharedProblemDetails
{
  [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
  [JsonPropertyName("type")]
  [JsonPropertyOrder(-5)]
  public string? Type { get; set; }

  [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
  [JsonPropertyName("title")]
  [JsonPropertyOrder(-4)]
  public string? Title { get; set; }

  [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
  [JsonPropertyName("status")]
  [JsonPropertyOrder(-3)]
  public int? Status { get; set; }

  [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
  [JsonPropertyName("detail")]
  [JsonPropertyOrder(-2)]
  public string? Detail { get; set; }

  [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
  [JsonPropertyName("instance")]
  [JsonPropertyOrder(-1)]
  public string? Instance { get; set; }

  [JsonExtensionData]
  public IDictionary<string, object?> Extensions { get; set; } = new Dictionary<string, object?>(StringComparer.Ordinal);
}
