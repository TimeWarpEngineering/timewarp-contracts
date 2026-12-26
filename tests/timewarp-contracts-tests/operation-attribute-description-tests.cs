#region Purpose
// OperationAttribute.Description preserves nonblank summaries and treats blank text as absent.
#endregion

namespace OperationAttribute_;

public class Description_Given_
{
  [System.Runtime.CompilerServices.ModuleInitializer]
  internal static void Register() => RegisterTests<Description_Given_>();

  public static Task Blank_Text_Should_Clear_The_Summary()
  {
    OperationAttribute operationAttribute = new("notes.append");

    foreach (string? blank in new string?[] { null, "", " ", "\t\n" })
    {
      operationAttribute.Description = " Append a note. ";
      operationAttribute.Description.ShouldBe(" Append a note. ");
      operationAttribute.Description = blank;
      operationAttribute.Description.ShouldBeNull();
    }

    return Task.CompletedTask;
  }
}
