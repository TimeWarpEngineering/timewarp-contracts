#region Purpose
// Tri-state open-world hint on an operation request. Absence is unset, not false.
#endregion

#region Design
// Same tri-state encoding as DestructiveAttribute: presence is the unset test for generator
// and reflection readers alike. [OpenWorld] and [OpenWorld(true)] mean the operation
// reaches outside the app. [OpenWorld(false)] means it only touches local state. A generator
// matches TimeWarp.Contracts.OpenWorldAttribute by metadata name. The MCP specification tells
// clients to treat an omitted openWorldHint as true, so the catalog stores null and lets the
// projecting host omit the field. This package does not substitute that client default.
#endregion

namespace TimeWarp.Contracts;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class OpenWorldAttribute : Attribute
{
  public OpenWorldAttribute(bool isOpenWorld = true)
  {
    IsOpenWorld = isOpenWorld;
  }

  public bool IsOpenWorld { get; }
}
