# Agent Context — Flou

C# class library targeting .NET 10. Solution file: `Flou.slnx`.

## Commands

```
make build       # dotnet build Flou.slnx
make test        # dotnet test  Flou.slnx
make clean       # dotnet clean Flou.slnx
make restore     # dotnet restore Flou.slnx
make run-hello   # run HelloWorldExample
make run-data    # run DataProcessingExample
```

Run `make help` to see all targets.

## Repository layout

```
src/Flou/           – library source (the only production code)
tests/Flou.Tests/   – test project
examples/           – runnable examples (HelloWorldExample, DataProcessingExample)
```

## Conventions

- Indentation: **tabs** (enforced by `.editorconfig`)
- Naming: **PascalCase** for all public types and members
- Use explicit types (not `var`) unless the type is immediately obvious from the right-hand side
- `Nullable` reference types are enabled — always handle nullability correctly
- Interfaces are prefixed with `I` (e.g., `IState`, `IStateHandler`)
- Strongly-typed IDs use the generic `Id<T>` wrapper — don't pass raw strings where an `Id<T>` is expected
- New public API must include XML `<summary>` doc comments

## Constraints

- Do not modify `Directory.Build.props` — it sets solution-wide properties
- Do not add NuGet dependencies to `src/Flou/` without discussion; the library is intentionally dependency-free
- Keep `StateMachineContext` fully serializable (no non-serializable fields or constructors that break JSON round-trips)
- `StateMachineDefinition` is immutable after `Build()` — do not add mutable state to it
