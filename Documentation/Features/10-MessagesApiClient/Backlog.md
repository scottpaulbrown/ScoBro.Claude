# Feature: Messages API Client

## Overview
Provide a clean `IClaudeMessageClient` for chat completion against the Anthropic Messages API, supporting stateless and multi-turn modes, structured JSON output, streaming, and cancellation — sharing result/stream types with the CLI session.

---

## Backlog Items

| ID | Task | Priority | Notes |
|----|------|----------|-------|
| MC-001 | Define `IClaudeMessageClient` interface | High | Interface-backed for testability (NFR-004) |
| MC-002 | Implement `ClaudeMessageClient` with `HttpClient` against the Anthropic Messages API | High | Prefer `System.Net.Http` + `System.Text.Json`; avoid third-party HTTP libs |
| MC-003 | Implement stateless `SendAsync(prompt)` — single-turn, no history | High | FR-015 |
| MC-004 | Implement `SendAsync<TResponse>(prompt)` for structured JSON output via `response_format` | High | FR-017 — derives JSON schema from `TResponse` via reflection |
| MC-005 | Implement raw schema overload `SendAsync(prompt, jsonSchema)` as an escape hatch | Medium | FR-018 |
| MC-006 | Implement `ConversationContext` type to hold message history for multi-turn use | High | FR-016 — caller owns and passes the context |
| MC-007 | Implement `SendAsync(prompt, context)` overload that appends to and returns updated context | High | FR-016 |
| MC-008 | Implement streaming `StreamAsync` returning `IAsyncEnumerable<ClaudeStreamEvent>` | High | FR-019 — reuse shared stream event types |
| MC-009 | Implement non-streaming `SendAsync` returning `ClaudeResult` | High | FR-019 |
| MC-010 | Accept `CancellationToken` on all request methods | High | FR-023 |
| MC-011 | Support per-request model override on all request methods | High | FR-020 |
| MC-012 | Support per-request system prompt override on all request methods | High | FR-021 |
| MC-013 | Support per-request tuning parameter overrides (`max_tokens`, `temperature`, etc.) | High | FR-022 |
| MC-014 | Return `ClaudeResult` / `ClaudeResult<TResponse>` error results on API errors; do not throw for expected failures | High | FR-009 |
| MC-015 | Deserialize `TResponse` from structured output and expose on `ClaudeResult<TResponse>` | High | FR-017 |
| MC-016 | Add `IClaudeMessageClient` registration to the DI extension method | High | FR-025 |
| MC-017 | Write unit tests for all request modes using a mock `HttpMessageHandler` | High | No live API calls in unit tests |
| MC-018 | Write unit tests for JSON schema derivation from C# types | High | |
| MC-019 | Write unit tests for `ConversationContext` accumulation across turns | Medium | |
