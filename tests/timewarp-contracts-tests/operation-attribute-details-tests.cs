#region Purpose
// OperationAttribute.Details is the long description. Blank means none.
#endregion

namespace OperationAttribute_;

using TimeWarp.Contracts;

public class Details_Given_
{
  [System.Runtime.CompilerServices.ModuleInitializer]
  internal static void Register() => RegisterTests<Details_Given_>();

  public static Task A_Value_Should_Keep_The_Long_Text_And_The_Name()
  {
    OperationAttribute operationAttribute = new("notes.append")
    {
      Description = "Append a note to the log.",
      Details = "Appends one line to the note log."
    };

    operationAttribute.Details.ShouldBe("Appends one line to the note log.");
    operationAttribute.Description.ShouldBe("Append a note to the log.");
    operationAttribute.Name.ShouldBe("notes.append");
    return Task.CompletedTask;
  }

  public static Task A_Raw_String_Should_Keep_Its_Line_Breaks()
  {
    OperationAttribute operationAttribute = new("notes.append")
    {
      Details =
        """
        Appends one line to the note log.
        The id names the note.
        """
    };

    operationAttribute.Details.ShouldBe("Appends one line to the note log.\nThe id names the note.");
    operationAttribute.Name.ShouldBe("notes.append");
    return Task.CompletedTask;
  }

  public static Task Omitted_Should_Have_No_Long_Text()
  {
    OperationAttribute operationAttribute = new("multi_query");

    operationAttribute.Details.ShouldBeNull();
    operationAttribute.Name.ShouldBe("multi_query");
    return Task.CompletedTask;
  }

  public static Task Whitespace_Should_Have_No_Long_Text()
  {
    OperationAttribute spacesOperationAttribute = new("get_symbol") { Details = "  " };
    OperationAttribute emptyOperationAttribute = new("get_symbol") { Details = "" };
    OperationAttribute tabsOperationAttribute = new("get_symbol") { Details = " \t " };
    OperationAttribute newlineOperationAttribute = new("get_symbol") { Details = "\n" };

    spacesOperationAttribute.Details.ShouldBeNull();
    emptyOperationAttribute.Details.ShouldBeNull();
    tabsOperationAttribute.Details.ShouldBeNull();
    newlineOperationAttribute.Details.ShouldBeNull();
    spacesOperationAttribute.Name.ShouldBe("get_symbol");
    return Task.CompletedTask;
  }
}
