#region Purpose
// The operation catalog carries Details beside Description and omits it when the long text is absent.
#endregion

namespace OperationCatalog_;

using System.Text.Json;
using System.Text.Json.Serialization;
using TimeWarp.Contracts;

public class Details_Given_
{
  [System.Runtime.CompilerServices.ModuleInitializer]
  internal static void Register() => RegisterTests<Details_Given_>();

  private static readonly JsonSerializerOptions CatalogJson = new()
  {
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
  };

  public static Task A_Long_Description_Should_Appear_Beside_The_Summary()
  {
    OperationAttribute attribute = new("notes.append")
    {
      Description = "Append a note to the log.",
      Details =
        """
        Appends one line to the note log.
        The id names the note.
        """
    };
    OperationCatalog catalog = Catalog(attribute);
    string json = JsonSerializer.Serialize(catalog, CatalogJson);

    catalog.Operations[0].Description.ShouldBe("Append a note to the log.");
    catalog.Operations[0].Details.ShouldBe("Appends one line to the note log.\nThe id names the note.");
    json.ShouldContain("\"description\":\"Append a note to the log.\"");
    json.ShouldContain("\"details\":\"Appends one line to the note log.\\nThe id names the note.\"");
    return Task.CompletedTask;
  }

  public static Task An_Omitted_Long_Description_Should_Be_Absent_From_Catalog_Output()
  {
    OperationAttribute attribute = new("multi_query") { Description = "Run several queries." };
    OperationCatalog catalog = Catalog(attribute);
    string json = JsonSerializer.Serialize(catalog, CatalogJson);

    attribute.Details.ShouldBeNull();
    catalog.Operations[0].Details.ShouldBeNull();
    catalog.Operations[0].Description.ShouldBe("Run several queries.");
    json.ShouldContain("\"description\":\"Run several queries.\"");
    json.ShouldNotContain("\"details\"");
    return Task.CompletedTask;
  }

  public static Task A_Blank_Long_Description_Should_Be_Absent_From_Catalog_Output()
  {
    OperationAttribute attribute = new("notes.append") { Details = "   " };
    OperationCatalog catalog = Catalog(attribute);
    string json = JsonSerializer.Serialize(catalog, CatalogJson);

    attribute.Details.ShouldBeNull();
    catalog.Operations[0].Details.ShouldBeNull();
    json.ShouldContain("\"name\":\"notes.append\"");
    json.ShouldNotContain("\"details\"");
    return Task.CompletedTask;
  }

  private static OperationCatalog Catalog(OperationAttribute attribute) =>
    new()
    {
      Name = "roslynk",
      Operations =
      [
        new OperationDescriptor
        {
          Name = attribute.Name,
          Description = attribute.Description,
          Details = attribute.Details,
          Group = attribute.Group,
          Title = attribute.Title,
          Kind = OperationKind.Command,
          Members = [],
          ReturnType = "Response"
        }
      ]
    };
}
