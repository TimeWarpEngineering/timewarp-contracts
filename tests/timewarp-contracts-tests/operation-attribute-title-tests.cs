#region Purpose
// OperationAttribute.Title is an optional human-readable name. Blank means no title.
#endregion

namespace OperationAttribute_;

using TimeWarp.Contracts;

public class Title_Given_
{
  [System.Runtime.CompilerServices.ModuleInitializer]
  internal static void Register() => RegisterTests<Title_Given_>();

  public static Task A_Value_Should_Keep_The_Title_And_The_Name()
  {
    OperationAttribute operationAttribute = new("rename_symbol") { Title = "Rename symbol" };

    operationAttribute.Title.ShouldBe("Rename symbol");
    operationAttribute.Name.ShouldBe("rename_symbol");
    return Task.CompletedTask;
  }

  public static Task Omitted_Should_Have_No_Title()
  {
    OperationAttribute operationAttribute = new("multi_query");

    operationAttribute.Title.ShouldBeNull();
    operationAttribute.Name.ShouldBe("multi_query");
    return Task.CompletedTask;
  }

  public static Task Whitespace_Should_Have_No_Title()
  {
    OperationAttribute spacesOperationAttribute = new("get_symbol") { Title = "  " };
    OperationAttribute emptyOperationAttribute = new("get_symbol") { Title = "" };
    OperationAttribute tabsOperationAttribute = new("get_symbol") { Title = " \t " };

    spacesOperationAttribute.Title.ShouldBeNull();
    emptyOperationAttribute.Title.ShouldBeNull();
    tabsOperationAttribute.Title.ShouldBeNull();
    spacesOperationAttribute.Name.ShouldBe("get_symbol");
    return Task.CompletedTask;
  }
}
