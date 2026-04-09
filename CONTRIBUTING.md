# Contributing to Flou

Fork the repo → create a branch → make your change → run `make test` → open a PR.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- `make` (any POSIX-compatible version)

No other tools or accounts are required.

## Local setup

```bash
git clone <your-fork>
cd flou
make restore
make build
make test
```

## Workflow

1. **Branch** off `main`. Use a short, descriptive name (`fix/guard-null-check`,
   `feat/messagepack-serializer`).
2. **Keep changes focused.** One logical change per PR.
3. **Run `make test`** before pushing. PRs with failing tests will not be reviewed.
4. **Add tests** for any new behaviour in `tests/Flou.Tests/`.
5. **Update docs** if your change affects public API or adds a new concept.
6. **Open the PR** against `main` with a clear title and a one-paragraph description
   of *what* changed and *why*.

## Code conventions

See [AGENTS.md](AGENTS.md) for the full list. The short version:

- Tabs, PascalCase, explicit types, nullable-aware
- XML doc comments on all new public members
- No external dependencies in `src/Flou/`

## What not to contribute

- Changes to auto-generated files (`bin/`, `obj/`)
- Reformatting-only PRs (the `.editorconfig` handles formatting)
- Features outside the core state machine engine — open an issue first to discuss scope
