#region Purpose
// OperationAttribute.Group is optional purpose metadata. Blank means ungrouped.
#endregion

namespace OperationAttribute_;

using TimeWarp.Contracts;

public class Group_Given_
{
  [System.Runtime.CompilerServices.ModuleInitializer]
  internal static void Register() => RegisterTests<Group_Given_>();

  public static Task A_Value_Should_Keep_The_Group_And_The_Name()
  {
    OperationAttribute operationAttribute = new("get_symbol") { Group = "symbols" };

    operationAttribute.Group.ShouldBe("symbols");
    operationAttribute.Name.ShouldBe("get_symbol");
    return Task.CompletedTask;
  }

  public static Task Dotted_Or_Spaced_Segments_Should_Stay_As_Written()
  {
    OperationAttribute dottedOperationAttribute = new("rename_symbol") { Group = "edit.symbol" };
    OperationAttribute spacedOperationAttribute = new("rename_parameter") { Group = "edit symbol" };

    dottedOperationAttribute.Group.ShouldBe("edit.symbol");
    dottedOperationAttribute.Name.ShouldBe("rename_symbol");
    spacedOperationAttribute.Group.ShouldBe("edit symbol");
    spacedOperationAttribute.Name.ShouldBe("rename_parameter");
    return Task.CompletedTask;
  }

  public static Task Omitted_Should_Be_Ungrouped()
  {
    OperationAttribute operationAttribute = new("multi_query");

    operationAttribute.Group.ShouldBeNull();
    operationAttribute.Name.ShouldBe("multi_query");
    return Task.CompletedTask;
  }

  public static Task Whitespace_Should_Be_Ungrouped()
  {
    OperationAttribute spacesOperationAttribute = new("get_symbol") { Group = "  " };
    OperationAttribute emptyOperationAttribute = new("get_symbol") { Group = "" };
    OperationAttribute tabsOperationAttribute = new("get_symbol") { Group = " \t " };

    spacesOperationAttribute.Group.ShouldBeNull();
    emptyOperationAttribute.Group.ShouldBeNull();
    tabsOperationAttribute.Group.ShouldBeNull();
    spacesOperationAttribute.Name.ShouldBe("get_symbol");
    return Task.CompletedTask;
  }
}
