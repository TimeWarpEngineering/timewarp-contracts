#region Purpose
// Transports that expose one operation. Each host fills the binding it owns.
#endregion

#region Design
// A null binding means that transport does not expose the operation.
// HTTP, CLI, and MCP stay siblings so a projection can read one without the others.
#endregion

namespace TimeWarp.Contracts;

public sealed class OperationBindings
{
  [TypeStemIdentifier("Hosts bind this property by the transport name. The short name is the shipped contract.")]
  public HttpOperationBinding? Http { get; init; }

  [TypeStemIdentifier("Hosts bind this property by the transport name. The short name is the shipped contract.")]
  public CliOperationBinding? Cli { get; init; }

  [TypeStemIdentifier("Hosts bind this property by the transport name. The short name is the shipped contract.")]
  public McpOperationBinding? Mcp { get; init; }
}
