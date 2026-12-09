#region Purpose
// Reasoned opt-out from the type-stem identifier rule for a shipped name.
#endregion

#region Design
// TWA0023 matches this attribute by simple name. A non-empty reason is required.
// The attribute stays internal: it records a naming decision for this assembly and is not part of the package contract.
#endregion

namespace TimeWarp.Contracts;

[AttributeUsage(
  AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Parameter,
  AllowMultiple = false,
  Inherited = false)]
internal sealed class TypeStemIdentifierAttribute : Attribute
{
  public string Reason { get; }

  public TypeStemIdentifierAttribute(string reason)
  {
    Reason = reason;
  }
}
