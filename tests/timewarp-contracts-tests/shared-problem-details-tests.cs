#region Purpose
// Default JSON options must preserve the framework problem details names.
#endregion

namespace SharedProblemDetails_;

public class Default_Json_Options_Given_
{
  [System.Runtime.CompilerServices.ModuleInitializer]
  internal static void Register() => RegisterTests<Default_Json_Options_Given_>();

  public static Task Standard_Fields_Should_Round_Trip_Outside_Extensions()
  {
    const string Json = """{"type":"about:blank","title":"Not Found","status":404,"detail":"Missing note","instance":"/notes/1"}""";

    SharedProblemDetails sharedProblemDetails =
      JsonSerializer.Deserialize<SharedProblemDetails>(Json, JsonSerializerOptions.Default).ShouldNotBeNull();

    sharedProblemDetails.Type.ShouldBe("about:blank");
    sharedProblemDetails.Title.ShouldBe("Not Found");
    sharedProblemDetails.Status.ShouldBe(404);
    sharedProblemDetails.Detail.ShouldBe("Missing note");
    sharedProblemDetails.Instance.ShouldBe("/notes/1");
    sharedProblemDetails.Extensions.ShouldBeEmpty();
    JsonSerializer.Serialize(sharedProblemDetails, JsonSerializerOptions.Default).ShouldBe(Json);
    return Task.CompletedTask;
  }
}
