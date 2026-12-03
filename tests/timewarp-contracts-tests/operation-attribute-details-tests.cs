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
    OperationAttribute attribute = new("notes.append")
    {
      Description = "Append a note to the log.",
      Details = "Appends one line to the note log."
    };

    attribute.Details.ShouldBe("Appends one line to the note log.");
    attribute.Description.ShouldBe("Append a note to the log.");
    attribute.Name.ShouldBe("notes.append");
    return Task.CompletedTask;
  }

  public static Task A_Raw_String_Should_Keep_Its_Line_Breaks()
  {
    OperationAttribute attribute = new("notes.append")
    {
      Details =
        """
        Appends one line to the note log.
        The id names the note.
        """
    };

    attribute.Details.ShouldBe("Appends one line to the note log.\nThe id names the note.");
    attribute.Name.ShouldBe("notes.append");
    return Task.CompletedTask;
  }

  public static Task Omitted_Should_Have_No_Long_Text()
  {
    OperationAttribute attribute = new("multi_query");

    attribute.Details.ShouldBeNull();
    attribute.Name.ShouldBe("multi_query");
    return Task.CompletedTask;
  }

  public static Task Whitespace_Should_Have_No_Long_Text()
  {
    OperationAttribute spaces = new("get_symbol") { Details = "  " };
    OperationAttribute empty = new("get_symbol") { Details = "" };
    OperationAttribute tabs = new("get_symbol") { Details = " \t " };
    OperationAttribute newline = new("get_symbol") { Details = "\n" };

    spaces.Details.ShouldBeNull();
    empty.Details.ShouldBeNull();
    tabs.Details.ShouldBeNull();
    newline.Details.ShouldBeNull();
    spaces.Name.ShouldBe("get_symbol");
    return Task.CompletedTask;
  }
}
