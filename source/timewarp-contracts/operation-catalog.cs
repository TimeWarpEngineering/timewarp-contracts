#region Purpose
// Catalog document whose projections are --capabilities, OpenAPI, and MCP tools/list.
#endregion

#region Design
// Generalizes a CLI capabilities document: the same entries project to HTTP, CLI, and MCP.
// Name, version, and description identify the catalog (the tool or app), not one operation.
// Serialization policy (camelCase, null omission) belongs to the projecting host.
#endregion

namespace TimeWarp.Contracts;

public sealed class OperationCatalog
{
  public string? Name { get; init; }

  public string? Version { get; init; }

  public string? Description { get; init; }

  public required IReadOnlyList<OperationDescriptor> Operations { get; init; }
}
