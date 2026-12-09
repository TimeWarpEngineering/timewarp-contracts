#region Purpose
// HTTP binding of one operation: route template and verb.
#endregion

#region Design
// Verb is text (Get, Post, Put, Delete) so this package does not reference the foundation HTTP enum.
// The template's [ApiRoute] generator is the writer. CLI and MCP hosts leave this null.
#endregion

namespace TimeWarp.Contracts;

public sealed class HttpOperationBinding
{
  public required string Route { get; init; }

  public required string Verb { get; init; }
}
