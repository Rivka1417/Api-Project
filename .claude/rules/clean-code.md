# Clean Code

Write all new and changed code following Clean Code principles:

- **Meaningful names:** descriptive, intention-revealing names for classes, methods, variables and parameters; no abbreviations or single letters (except short loop indexes). Follow C# conventions: PascalCase for types, methods and properties; camelCase for locals and parameters; private fields start with an underscore followed by camelCase; `I` prefix for interfaces; `Async` suffix for async methods.
- **Small, focused methods:** each method does one thing at one level of abstraction. Extract helpers instead of writing long methods or deep nesting; prefer early returns (guard clauses).
- **Single responsibility:** each class has one reason to change.
- **Read-only dependencies:** store every dependency injected through the constructor in a `private readonly` field (written in that order), so it can't be reassigned after construction.
- **No duplication (DRY):** reuse existing services, repositories and AutoMapper mappings rather than copying logic.
- **No magic values:** use named constants or configuration instead of literal numbers and strings.
- **Clear error handling:** throw specific exceptions; don't swallow exceptions or return `null` to signal errors when an exception fits better.
- **Comments explain why, not what:** make the code self-explanatory.
- **No dead code:** don't leave unused code: no unused methods, classes, variables, parameters, `using` directives, unreachable code or commented-out code. Remove it rather than keeping it "just in case".
- **Consistency:** match the existing style, structure and formatting of the surrounding code.
