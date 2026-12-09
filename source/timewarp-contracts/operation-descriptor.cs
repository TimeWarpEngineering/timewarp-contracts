#region Purpose
// One catalog entry: canonical name, summary, long description, purpose group, tool hints, kind, members, success type, and bindings.
#endregion

#region Design
// ReturnType is the success type's display name. Hosts that return OneOf of that type and
// SharedProblemDetails record the success type; the problem type is shared and is not repeated
// on each entry. Bindings are optional and are filled by the host that owns each transport.
// Description is the summary copied from OperationAttribute.Description. Hosts list that summary.
// Details is the long text copied from OperationAttribute.Details: OpenAPI description, the MCP
// tool description body, and CLI long help. Null means none. A newline in Details is a line break.
// Hosts keep those breaks and do not join lines.
// Group is copied from OperationAttribute.Group. Null means ungrouped. It is metadata: a host
// does not prefix OperationDescriptor.Name, an HTTP route, or a CLI pattern with it.
// Title, DestructiveHint, and OpenWorldHint are copied from the request: Title from
// OperationAttribute.Title, the two bools from DestructiveAttribute and OpenWorldAttribute.
// Null means the request did not state that hint. False is a stated false, so hosts omit null
// and still write false. The hints sit on the operation, not on McpOperationBinding, because a
// CLI catalog projects them when the MCP binding is null. They never change the route or the tool name.
#endregion

namespace TimeWarp.Contracts;

public sealed class OperationDescriptor
{
  public required string Name { get; init; }

  public string? Description { get; init; }

  public string? Details { get; init; }

  public string? Group { get; init; }

  public string? Title { get; init; }

  public bool? DestructiveHint { get; init; }

  public bool? OpenWorldHint { get; init; }

  [TypeStemIdentifier("Hosts bind this property by the name Kind. The short name is the shipped catalog contract.")]
  public required OperationKind Kind { get; init; }

  public required IReadOnlyList<OperationMember> Members { get; init; }

  public required string ReturnType { get; init; }

  [TypeStemIdentifier("Hosts bind this property by the name Bindings. The short name is the shipped catalog contract.")]
  public OperationBindings? Bindings { get; init; }
}
