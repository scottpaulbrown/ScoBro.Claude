# Claude Code Instructions

## Clean Code Standards

- Use descriptive, intention-revealing names for variables, methods, and classes. Never use abbreviations or single-letter names except for loop counters.
- Keep methods small and focused — a method should do one thing and do it well. If a method exceeds ~20 lines, consider breaking it apart.
- Avoid magic numbers and strings. Extract constants with meaningful names.
- Remove dead code immediately. Do not comment out code — use version control instead.
- Keep nesting shallow. Prefer early returns (guard clauses) over deeply nested conditionals.
- Write code that reads like prose. The code itself should communicate intent; comments should explain *why*, never *what*.
- Avoid duplication (DRY). If you write the same logic twice, extract it.
- Limit method parameters to three or fewer. If more are needed, introduce a parameter object.
- Avoid output arguments. Methods should return values rather than mutate arguments passed in.

## SOLID Principles

### Single Responsibility Principle
Each class has exactly one reason to change. If a class handles multiple concerns (e.g., data access and business logic), split it.

### Open/Closed Principle
Classes are open for extension but closed for modification. Use abstraction (interfaces, base classes) to allow new behavior without changing existing code.

### Liskov Substitution Principle
Derived classes must be substitutable for their base classes without altering the correctness of the program. Never override a method in a way that weakens preconditions or strengthens postconditions.

### Interface Segregation Principle
Prefer small, focused interfaces over large, general-purpose ones. Clients should not be forced to depend on methods they do not use.

### Dependency Inversion Principle
Depend on abstractions, not concretions. High-level modules must not depend on low-level modules. Inject dependencies through constructors or method parameters rather than instantiating them internally.

## Unit Testing Standards

- Every class must have a corresponding unit test class.
- Tests must cover all public methods, including edge cases and error paths.
- Follow the Arrange-Act-Assert (AAA) pattern in every test.
- Test names must describe the scenario and expected outcome: `MethodName_Condition_ExpectedResult`.
- Tests must be independent — no shared mutable state between tests, no ordering dependencies.
- Mock external dependencies (databases, HTTP clients, file systems) so tests run in isolation and without side effects.
- Aim for one assertion per test where practical. Multiple assertions are acceptable when they verify a single logical outcome.
- Do not test private methods directly. Test them through the public interface.
- Maintain test coverage for all business logic. Infrastructure and framework wiring may be excluded from unit tests but should be covered by integration tests.
- Tests must run fast. A unit test suite should complete in seconds, not minutes.

### Testing Framework
- All unit tests must be written using **NUnit**. Do not introduce any other third-party testing packages (e.g., xUnit, MSTest, Shouldly, FluentAssertions).
- Use NUnit's built-in assertion library (`Assert.That` with NUnit constraints) for all assertions.
- Use `[TestFixture]` to mark test classes, `[Test]` for individual tests, `[SetUp]` / `[TearDown]` for per-test setup and cleanup, and `[TestCase]` for data-driven tests.

## XML Documentation Comments

- Every public and protected type (class, interface, struct, enum, delegate) must have an XML `<summary>` comment describing its purpose.
- Every public and protected member (method, property, field, event, constructor) must have an XML `<summary>` comment.
- Method parameters must be documented with `<param name="...">` tags.
- Return values must be documented with a `<returns>` tag when the return type is not `void`.
- Exceptions that a method explicitly throws must be documented with `<exception cref="...">` tags.
- When creating or updating any code element, add or update its XML comment at the same time — do not leave documentation as a follow-up task.
- Comments must describe intent and behavior, not restate the signature. `/// <summary>Gets the name.</summary>` on a `GetName()` method adds no value; explain what the name represents or where it comes from.
