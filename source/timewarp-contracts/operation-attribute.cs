#region Purpose
// Canonical name, summary, long description, purpose group, and title of a transport-neutral operation.
#endregion

#region Design
// Generators derive kind from the request's TimeWarp.Mediator interfaces. IQuery<T> gives
// Query. Test IIdempotentCommand and IIdempotentCommand<T> before ICommand and ICommand<T>
// because the idempotent interfaces extend the command interfaces. The more specific match
// gives IdempotentCommand, otherwise a command gives Command. Skip requests with no match.
// The host chooses the HTTP verb independently.
//
// Generators derive members from request properties without runtime reflection. Name is
// the property identifier. The required modifier wins over nullability and initializers.
// Otherwise only a non-nullable property without an initializer is required. Default is the
// initializer text, omitted when absent. Allowed values are the enum's named constants in
// declaration order. Description comes from DescriptionAttribute. See readme.md for details.
//
// Description, Details, Group and Title treat null, empty or whitespace-only text as absent.
// Generators read attribute metadata without running setters, so each must apply this rule.
// Description is the summary hosts list. It is a named argument so the constructor stays the name.
// Details is the long text: OpenAPI description, the MCP tool description body, and CLI long help.
// Hosts copy it beside Description. A multi-line value is a C# raw string literal. The compiler
// removes the indent shared with the closing delimiter. Hosts keep the remaining line breaks.
// Group is purpose metadata for every transport. It never prefixes a route pattern or a
// command name, so the CLI command stays the operation name.
// Title is the human-readable name.
// Destructive and open-world stay off this attribute. A generator can see an omitted named
// bool, but reflection reads it as false, so those two are DestructiveAttribute and
// OpenWorldAttribute, where presence means stated for every reader.
// HTTP route, CLI pattern, and MCP tool name are bindings, filled by each host, not this attribute.
#endregion

namespace TimeWarp.Contracts;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class OperationAttribute : Attribute
{
  public OperationAttribute(string name)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(name);
    Name = name;
  }

  public string Name { get; }

  public string? Description
  {
    get => field;
    set => field = string.IsNullOrWhiteSpace(value) ? null : value;
  }

  public string? Details
  {
    get => field;
    set => field = string.IsNullOrWhiteSpace(value) ? null : value;
  }

  public string? Group
  {
    get => field;
    set => field = string.IsNullOrWhiteSpace(value) ? null : value;
  }

  public string? Title
  {
    get => field;
    set => field = string.IsNullOrWhiteSpace(value) ? null : value;
  }
}
