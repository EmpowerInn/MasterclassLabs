# AGENTS.md

## Build and test
- Build: dotnet build
- Test: dotnet test (all tests must pass before you finish)

## Conventions
- Target .NET 10 and C# 14; use the isolated worker model for Functions.
- Use decimal for money and DateOnly for stay dates.
- Use parameterized SQL only; never build SQL with string concatenation.

## Boundaries
- Never commit secrets, connection strings or local.settings.json.
- Do not add NuGet packages without asking first.
- Do not change public HTTP routes or response shapes.
