# Feature: Testing

## Overview
Establish the test project, fake CLI infrastructure, and test coverage strategy to ensure the library is reliable and consumers can easily mock it in their own test suites.

---

## Backlog Items

| ID | Task | Priority | Notes |
|----|------|----------|-------|
| TS-001 | Set up `ScoBro.Claude.Tests` xUnit (or NUnit) project | High | PS-003 |
| TS-002 | Implement a `FakeClaudeProcess` / in-process CLI stub for unit tests | High | NFR-005 — avoids real CLI dependency in tests |
| TS-003 | Ensure all public-facing types are interface-backed (`IClaudeSession`, etc.) | High | NFR-004 — consumers can mock without the real library |
| TS-004 | Write unit tests for session lifecycle (create, dispose, unexpected exit) | High | |
| TS-005 | Write unit tests for non-streaming `SendAsync` happy path and error cases | High | |
| TS-006 | Write unit tests for streaming `StreamAsync` happy path and error cases | High | |
| TS-007 | Write unit tests for operation-level cancellation | High | CA-008 |
| TS-008 | Write unit tests for session-level cancellation | High | CA-009 |
| TS-009 | Write unit tests for environment variable injection | Medium | EC-006 |
| TS-010 | Write unit tests for response model parsing (well-formed and malformed input) | High | RM-009 |
| TS-011 | Write unit tests for logging output at expected levels | Medium | LG-010 |
| TS-012 | Configure code coverage reporting in CI | Medium | CI-004 |
| TS-013 | Investigate whether any container-specific behavior requires integration tests with a real CLI | Medium | OQ-004 |
| TS-014 | Create `ScoBro.Claude.IntegrationTests` project (NUnit, separate from the unit test project) | High | NFR-008 — real external dependencies; must not run in standard CI without an API key |
| TS-015 | Implement a Messages API smoke test: configure `IClaudeMessageClient` with a real API key, send a minimal prompt, and assert a non-empty successful response is returned | High | NFR-009 — validates end-to-end wiring of `ScoBroClaudeOptions`, DI registration, and the HTTP client |
| TS-016 | Document how to supply the API key for integration tests (environment variable or user-secrets) so the test can be run locally and in authorised CI pipelines without committing secrets | High | TS-015 — integration tests must fail fast with a clear message when the key is absent rather than making unauthenticated requests |
