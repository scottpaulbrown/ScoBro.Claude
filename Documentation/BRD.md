# Business Requirements Document

## Document Information
| Field | Value |
|-------|-------|
| Project Name | ScoBro.Claude — .NET Claude Code CLI & Messages API Library |
| Version | 0.1 - Draft |
| Status | In Progress |
| Last Updated | 2026-04-21 |

---

## 1. Executive Summary

ScoBro.Claude is a .NET package library with two complementary capabilities: it abstracts the Claude Code CLI for agentic coding workflows, and it provides a clean client for the Anthropic Messages API for chat completion. Both surfaces share common abstractions (result types, streaming models, logging) and are configured through a unified options model with `IConfiguration` binding support.

---

## 2. Business Objectives

1. Allow consuming applications to specify the working directory path where CLI commands are executed.
2. Provide real-time streaming of both CLI and Messages API responses back to the calling code.
3. Provide a Messages API client for chat completion with support for structured JSON output derived from C# types.
4. Expose a unified configuration model bindable from `IConfiguration` covering both CLI and Messages API concerns.

---

## 3. Scope

### In Scope
- Session management (create, maintain, dispose) against the Claude Code CLI
- Multi-turn prompt/response communication within a CLI session
- Real-time streaming of CLI and Messages API output with configurable granularity
- Awaitable full-response mode for both CLI and Messages API
- Operation-level and session-level cancellation
- Per-session environment variable configuration (CLI)
- Strongly typed response models parsed from CLI and Messages API output
- Messages API client for chat completion (stateless and opt-in multi-turn)
- Structured JSON output via `response_format`, schema derived from C# generic type or raw JSON schema string
- Unified top-level options object covering both CLI and Messages API configuration
- `IConfiguration` binding via extension method for options registration
- Comprehensive structured logging via `Microsoft.Extensions.Logging`
- Interface-backed design for consumer testability

### Out of Scope
- CLI installation, update, or version management
- JSON output schema generation or structured file writing (caller's responsibility via prompts)
- Multi-session concurrency management or session pooling
- Any UI or end-user-facing components

---

## 4. Actors / Stakeholders

| Actor | Type | Description |
|-------|------|-------------|
| .NET Developer | Human | Primary consumer; integrates the library into CLI tools, web APIs, background services, or desktop applications |
| Automated System | Non-Human | CI/CD pipelines, scheduled jobs, or build tooling that invoke the library at runtime without a human present |
| Claude Code CLI | External System | The underlying CLI process that the library wraps and communicates with |
| Anthropic Messages API | External System | HTTP API used by the Messages API client for chat completion and structured output |

---

## 5. Functional Requirements

| ID | Requirement | Priority | Notes |
|----|-------------|----------|-------|
| FR-001 | The library must support multi-turn conversation sessions with the Claude Code CLI | High | A session maintains context across multiple prompts |
| FR-002 | The working directory must be configurable once per session at session creation time | High | Cannot be changed mid-session |
| FR-003 | The library must support real-time streaming of CLI responses at a configurable granularity | High | Granularity (e.g., token, line, chunk) is caller-configurable |
| FR-004 | Streaming must be optional; the library must also support awaiting a complete response | High | Caller chooses streaming vs. non-streaming per request |
| FR-005 | Sessions must be managed via an `IDisposable` / `using` block pattern | High | Ensures deterministic cleanup of the underlying CLI process |
| FR-006 | Disposing a session must gracefully terminate the underlying CLI process | High | No orphaned processes left behind |
| FR-007 | The library must support operation-level cancellation | High | Cancels the current in-flight request; session remains open and usable |
| FR-008 | The library must support session-level cancellation | High | Terminates the entire session; no further requests can be made |
| FR-009 | All operations must return result objects that surface success/failure and error details | High | Callers decide how to handle errors; library does not throw for expected failure cases |
| FR-010 | A session must process only one request at a time | High | Concurrent requests on the same session are not supported |
| FR-011 | The library must allow per-session configuration of environment variables passed to the CLI process | High | e.g., `ANTHROPIC_API_KEY` and other CLI env vars |
| FR-012 | The library must parse raw CLI output into strongly typed response objects | High | Consumers receive typed models, not raw strings |
| FR-013 | The library must integrate with `Microsoft.Extensions.Logging` (`ILogger`) for comprehensive internal diagnostics | High | Covers session lifecycle, request/response events, errors, and cancellations |
| FR-014 | The library must provide a Messages API client (`IClaudeMessageClient`) for chat completion against the Anthropic Messages API | High | Separate entry point from `IClaudeSession`; shares common result/stream types |
| FR-015 | The Messages API client must support stateless single-turn requests by default | High | No history maintained by the library |
| FR-016 | The Messages API client must support opt-in multi-turn conversations via a conversation context object the caller manages | High | Library appends to the context; caller passes it between turns |
| FR-017 | The Messages API client must support structured JSON output via `response_format`, with schema derived from a caller-supplied C# generic type | High | Primary API: `SendAsync<TResponse>(prompt)` |
| FR-018 | The Messages API client must accept a raw JSON schema string as an escape hatch when type-derived schema is insufficient | Medium | |
| FR-019 | The Messages API client must support both streaming (`IAsyncEnumerable`) and non-streaming (awaitable) modes, sharing stream event types with the CLI | High | FR-003, FR-004 — consistent API surface |
| FR-020 | A default Claude model must be configurable on the Messages API client, overridable per-request | High | |
| FR-021 | A system prompt must be configurable as a client-level default and overridable per-request | High | |
| FR-022 | API tuning parameters (`max_tokens`, `temperature`, etc.) must be configurable as client-level defaults and overridable per-request | High | Unset parameters defer to the Anthropic API's own defaults |
| FR-023 | The Messages API client must support `CancellationToken` on all request methods, consistent with the CLI cancellation model | High | |
| FR-024 | A single top-level `ScoBroClaudeOptions` object must cover configuration for both the CLI session and the Messages API client, including API key | High | Unified options model |
| FR-025 | The library must provide an `IConfiguration`-binding extension method for registering all options at startup | High | e.g., `services.AddScoBroClaude(configuration)` reads from `appsettings.json` |

---

## 6. Non-Functional Requirements

| ID | Category | Requirement | Priority |
|----|----------|-------------|----------|
| NFR-001 | Compatibility | Target framework is .NET 10 only | High |
| NFR-002 | Distribution | Published as a public NuGet package on NuGet.org | High |
| NFR-003 | Versioning | Versioned with SemVer; API is considered unstable (0.x) during early development — breaking changes permitted between minor versions | High |
| NFR-004 | Testability | Core library components must be interface-backed so consumers can mock sessions and responses in their own test suites | High |
| NFR-005 | Testability | The library itself must include a unit test project using a fake/mock CLI process | High |
| NFR-006 | Observability | Comprehensive structured logging via `Microsoft.Extensions.Logging` at appropriate log levels (Debug, Info, Warning, Error) | High |
| NFR-007 | Performance | No explicit targets defined; library should add minimal overhead over raw CLI throughput | Low |
| NFR-008 | Testability | The library must include a separate integration test project that exercises real external dependencies (Anthropic Messages API) using a properly configured API key | High |
| NFR-009 | Testability | The integration test suite must include at minimum a smoke test confirming the Messages API client can send a request and receive a valid response when configured with a real API key | High |

---

## 7. Assumptions & Constraints

### Assumptions
- The Claude Code CLI is already installed on the host machine and available on the system `PATH`
- The consuming application is responsible for ensuring the CLI is present before creating a session

### Constraints
- Target framework: .NET 10 only
- Third-party NuGet dependencies should be minimized; prefer BCL and `Microsoft.*` packages
- Package ID: `ScoBro.Claude`, published to NuGet.org
- API versioned as 0.x (unstable) during early development; breaking changes permitted between minor versions
- Must target the latest available Claude Code CLI version
- Must function correctly in containerized environments (no TTY, headless process execution)

---

## 8. Features

| # | Feature | Backlog |
|---|---------|---------|
| 01 | Project Setup | [Backlog](Features/01-ProjectSetup/Backlog.md) |
| 02 | CI/CD Pipeline | [Backlog](Features/02-CiCdPipeline/Backlog.md) |
| 03 | Session Management | [Backlog](Features/03-SessionManagement/Backlog.md) |
| 04 | Streaming | [Backlog](Features/04-Streaming/Backlog.md) |
| 05 | Cancellation | [Backlog](Features/05-Cancellation/Backlog.md) |
| 06 | Environment Configuration | [Backlog](Features/06-EnvironmentConfiguration/Backlog.md) |
| 07 | Response Models | [Backlog](Features/07-ResponseModels/Backlog.md) |
| 08 | Logging | [Backlog](Features/08-Logging/Backlog.md) |
| 09 | Testing | [Backlog](Features/09-Testing/Backlog.md) |
| 10 | Messages API Client | [Backlog](Features/10-MessagesApiClient/Backlog.md) |
| 11 | Configuration & DI | [Backlog](Features/11-ConfigurationAndDI/Backlog.md) |

---

## 9. Open Questions

| # | Question | Area |
|---|----------|------|
| OQ-001 | What is the exact streaming output format of the Claude Code CLI (JSON stream, plain text, SSE)? This determines the parsing strategy for FR-012. | Integrations |
| OQ-002 | Should partial streamed output received before an operation-level cancellation be surfaced to the caller, or discarded? | Business Rules |
| OQ-003 | What strongly typed model structure should represent a Claude response — a single type, a discriminated union of event types (e.g., text delta, tool use, message complete)? | Core Functionality |
| OQ-004 | Containerized environments have no TTY and may have different stdout/stderr buffering behavior. Does the Claude Code CLI require a TTY to function, and if so, does the library need to use a PTY (pseudo-terminal) emulation strategy? | Constraints |
| OQ-005 | Should partial streamed output received before an operation-level cancellation be surfaced to the caller, or silently discarded? | Business Rules |

---

## 10. Revision History

| Version | Date | Author | Summary |
|---------|------|--------|---------|
| 0.1 | 2026-04-21 | BRD Session | Initial scaffold |
| 0.2 | 2026-04-21 | BRD Session | Added Messages API client requirements (FR-014–FR-025), unified options model, IConfiguration binding |
| 0.3 | 2026-04-21 | BRD Session | Added integration test requirements (NFR-008, NFR-009) and Messages API smoke test backlog items |
