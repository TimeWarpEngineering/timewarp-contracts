# TimeWarp.Contracts

Transport-neutral operation contracts for HTTP, CLI, and MCP. One request class is the
operation. An HTTP host supplies the route and verb. TimeWarp.Nuru supplies CLI and MCP.
There is no second schema.

The library publishes from this repository as `TimeWarp.Contracts`, on its own prerelease
line. It targets `net11.0`. Dependencies are `TimeWarp.Mediator` and `OneOf`.
The marker interfaces a request implements (`IQuery<T>`,
`ICommand`, `IIdempotentCommand`, ...) come from `TimeWarp.Mediator`.

See the [package readme](source/timewarp-contracts/readme.md) for operation attributes,
tool hints, and examples.

Source lives in `source/timewarp-contracts/`. Contracts-only tests live in
`tests/timewarp-contracts-tests/`.

Install `bin/dev` from the repository root, then build and run the tests.

```bash
dotnet run --file tools/dev-cli/dev.cs -- self-install
./bin/dev build
./bin/dev test
```
