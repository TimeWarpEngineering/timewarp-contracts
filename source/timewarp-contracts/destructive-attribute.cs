#region Purpose
// Tri-state destructive hint on an operation request. Absence is unset, not false.
#endregion

#region Design
// A bool named argument on [Operation] would be tri-state for a generator, which sees
// whether the argument was written, but reflection fills an omitted property with its
// default, so a runtime reader would see false for a hint nobody stated. Presence of this
// attribute is the unset test both readers can make: a generator matches
// TimeWarp.Contracts.DestructiveAttribute by metadata name, and reflection finds the attribute
// or finds nothing. The constructor argument defaults to true, so [Destructive] and
// [Destructive(true)] are the same claim. [Destructive(false)] means the operation only adds
// data: it does not delete or overwrite.
// MCP clients treat an omitted destructiveHint as true, and they read it only when the tool
// is not read-only. This package stores null and does not substitute that client default.
// readOnlyHint and idempotentHint stay on the mediator kind. Hosts copy IsDestructive onto
// OperationDescriptor.DestructiveHint and leave that null when this attribute is absent.
#endregion

namespace TimeWarp.Contracts;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class DestructiveAttribute : Attribute
{
  public DestructiveAttribute(bool isDestructive = true)
  {
    IsDestructive = isDestructive;
  }

  public bool IsDestructive { get; }
}
