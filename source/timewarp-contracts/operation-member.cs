#region Purpose
// One derived member of an operation request: name, type, required, default, allowed values, description.
#endregion

#region Design
// Generators fill this type. This package does not reflect over request classes.
// Name is the property identifier. Required follows the required modifier, otherwise a
// non-nullable type with no initializer; a nullable annotation is optional unless required
// is also present, and required wins. Default is the initializer text, omitted when absent.
// AllowedValues are the enum's named constants. Description is DescriptionAttribute.
// The full rules are in readme.md.
#endregion

namespace TimeWarp.Contracts;

public sealed class OperationMember
{
  public required string Name { get; init; }

  public required string Type { get; init; }

  public required bool Required { get; init; }

  public string? DefaultValue { get; init; }

  public IReadOnlyList<string>? AllowedValues { get; init; }

  public string? Description { get; init; }
}
