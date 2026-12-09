#region Purpose
// The operation catalog reports tool hints and omits a hint the request did not state.
#endregion

namespace OperationCatalog_;

using System.Text.Json;
using System.Text.Json.Serialization;
using TimeWarp.Contracts;

public class ToolHints_Given_
{
  [System.Runtime.CompilerServices.ModuleInitializer]
  internal static void Register() => RegisterTests<ToolHints_Given_>();

  private static readonly JsonSerializerOptions CatalogJsonSerializerOptions = new()
  {
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
  };

  public static Task Stated_Hints_Should_Appear_Beside_The_Name()
  {
    OperationAttribute operationAttribute = new("notes.append")
    {
      Description = "Append a note to the log.",
      Title = "Append note"
    };
    OperationCatalog operationCatalog = Catalog(operationAttribute, new DestructiveAttribute(false), new OpenWorldAttribute(false));
    string json = JsonSerializer.Serialize(operationCatalog, CatalogJsonSerializerOptions);

    json.ShouldContain("\"name\":\"notes.append\"");
    json.ShouldContain("\"title\":\"Append note\"");
    json.ShouldContain("\"destructiveHint\":false");
    json.ShouldContain("\"openWorldHint\":false");
    json.ShouldContain("\"pattern\":\"notes.append {id}\"");
    json.ShouldNotContain("Append note notes.append");
    operationCatalog.Operations[0].Title.ShouldBe("Append note");
    operationCatalog.Operations[0].DestructiveHint.ShouldBe(false);
    operationCatalog.Operations[0].OpenWorldHint.ShouldBe(false);
    operationCatalog.Operations[0].Bindings!.Cli!.Pattern.ShouldBe("notes.append {id}");
    return Task.CompletedTask;
  }

  public static Task Bare_Hint_Attributes_Should_Report_True()
  {
    OperationAttribute operationAttribute = new("purge_cache") { Title = "Purge cache" };
    OperationCatalog operationCatalog = Catalog(operationAttribute, new DestructiveAttribute(), new OpenWorldAttribute());
    string json = JsonSerializer.Serialize(operationCatalog, CatalogJsonSerializerOptions);

    operationCatalog.Operations[0].DestructiveHint.ShouldBe(true);
    operationCatalog.Operations[0].OpenWorldHint.ShouldBe(true);
    json.ShouldContain("\"destructiveHint\":true");
    json.ShouldContain("\"openWorldHint\":true");
    return Task.CompletedTask;
  }

  public static Task Omitted_Hints_Should_Be_Absent_From_Catalog_Output()
  {
    OperationAttribute operationAttribute = new("multi_query");
    OperationCatalog operationCatalog = Catalog(operationAttribute, destructiveAttribute: null, openWorldAttribute: null);
    string json = JsonSerializer.Serialize(operationCatalog, CatalogJsonSerializerOptions);

    operationAttribute.Title.ShouldBeNull();
    operationCatalog.Operations[0].Title.ShouldBeNull();
    operationCatalog.Operations[0].DestructiveHint.ShouldBeNull();
    operationCatalog.Operations[0].OpenWorldHint.ShouldBeNull();
    json.ShouldContain("\"name\":\"multi_query\"");
    json.ShouldNotContain("\"title\"");
    json.ShouldNotContain("\"destructiveHint\"");
    json.ShouldNotContain("\"openWorldHint\"");
    return Task.CompletedTask;
  }

  public static Task A_Blank_Title_Should_Be_Absent_From_Catalog_Output()
  {
    OperationAttribute operationAttribute = new("notes.append") { Title = "   " };
    OperationCatalog operationCatalog = Catalog(operationAttribute, new DestructiveAttribute(false), openWorldAttribute: null);
    string json = JsonSerializer.Serialize(operationCatalog, CatalogJsonSerializerOptions);

    operationAttribute.Title.ShouldBeNull();
    operationCatalog.Operations[0].Title.ShouldBeNull();
    operationCatalog.Operations[0].DestructiveHint.ShouldBe(false);
    operationCatalog.Operations[0].OpenWorldHint.ShouldBeNull();
    json.ShouldContain("\"destructiveHint\":false");
    json.ShouldNotContain("\"title\"");
    json.ShouldNotContain("\"openWorldHint\"");
    return Task.CompletedTask;
  }

  private static OperationCatalog Catalog(
    OperationAttribute operationAttribute,
    DestructiveAttribute? destructiveAttribute,
    OpenWorldAttribute? openWorldAttribute) =>
    new()
    {
      Name = "roslynk",
      Operations =
      [
        new OperationDescriptor
        {
          Name = operationAttribute.Name,
          Description = operationAttribute.Description,
          Details = operationAttribute.Details,
          Group = operationAttribute.Group,
          Title = operationAttribute.Title,
          DestructiveHint = destructiveAttribute?.IsDestructive,
          OpenWorldHint = openWorldAttribute?.IsOpenWorld,
          Kind = OperationKind.Command,
          Members = [],
          ReturnType = "Response",
          Bindings = new OperationBindings
          {
            Cli = new CliOperationBinding { Pattern = operationAttribute.Name + " {id}" }
          }
        }
      ]
    };
}
