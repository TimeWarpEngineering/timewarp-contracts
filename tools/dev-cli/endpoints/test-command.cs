#region Purpose
// Run the test suite
#endregion
#region Design
// Executes dotnet test for all tests in the repository
// Handler stores the command and the cancellation token as fields so private methods take no parameters.
// Collects cobertura coverage to artifacts/coverage/coverage.cobertura.xml (Microsoft.Testing.Extensions.CodeCoverage)
// Streams test output via Amuru RunAsync by default; --quiet uses CaptureAsync
// Coverage flags have no typed option, so WithArguments appends them after the typed options.
#endregion

namespace DevCli.Commands;

[NuruRoute("test", Description = "Run the test suite")]
public sealed class TestCommand : ICommand<Unit>
{
  [Option("quiet", "q", Description = "Hide test output unless the command fails")]
  public bool Quiet { get; set; }

  internal sealed class Handler : IRequestHandler<TestCommand, Unit>
  {
    private readonly ITerminal Terminal;
    private TestCommand TestCommand = null!;
    private CancellationToken CancellationToken;
    private string RepoRoot = null!;

    public Handler(ITerminal terminal)
    {
      Terminal = terminal;
    }

    public async ValueTask<Unit> Handle(TestCommand command, CancellationToken ct)
    {
      TestCommand = command;
      CancellationToken = ct;

      if (!FindRepoRoot()) return Unit.Value;
      if (!await TestAsync()) return Unit.Value;

      Terminal.WriteLine("\nTests completed successfully!".Green());
      return Unit.Value;
    }

    private bool FindRepoRoot()
    {
      string? root = Git.FindRoot();
      if (root is null)
      {
        Terminal.WriteErrorLine("Error: could not find repository root.");
        Environment.ExitCode = 1;
        return false;
      }

      RepoRoot = root;
      Terminal.WriteLine("Running test suite...");
      return true;
    }

    private async Task<bool> TestAsync()
    {
      CommandResult commandResult = DotNet.Test()
        .WithConfiguration("Release")
        .WithResultsDirectory("artifacts/coverage")
        .WithArguments(
          "--coverage",
          "--coverage-output-format", "cobertura",
          "--coverage-output", "coverage.cobertura.xml")
        .WithWorkingDirectory(RepoRoot)
        .WithNoValidation()
        .Build();

      if (TestCommand.Quiet)
      {
        CommandOutput commandOutput = await commandResult.CaptureAsync(CancellationToken);
        if (!commandOutput.Success)
        {
          Terminal.WriteErrorLine(commandOutput.Combined);
          Terminal.WriteErrorLine("Tests failed!".Red());
          Environment.ExitCode = 1;
          return false;
        }

        return true;
      }

      int exitCode = await commandResult.RunAsync(CancellationToken);
      if (exitCode != 0)
      {
        Terminal.WriteErrorLine("Tests failed!".Red());
        Environment.ExitCode = exitCode;
        return false;
      }

      return true;
    }
  }
}