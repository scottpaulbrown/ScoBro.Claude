# Feature: Logging

## Overview
Integrate `Microsoft.Extensions.Logging` throughout the library to provide comprehensive diagnostics without forcing a specific logging framework on consumers.

---

## Backlog Items

| ID | Task | Priority | Notes |
|----|------|----------|-------|
| LG-001 | Add `Microsoft.Extensions.Logging.Abstractions` as a dependency | High | Abstractions only — no concrete provider |
| LG-002 | Accept `ILogger<T>` (or `ILoggerFactory`) via DI in session/factory constructors | High | NFR-006 |
| LG-003 | Log session lifecycle events (created, disposed, process started, process exited) at `Information` level | High | |
| LG-004 | Log each outbound prompt at `Debug` level | High | |
| LG-005 | Log each inbound stream event at `Trace` level | High | High frequency — must be `Trace` to avoid noise |
| LG-006 | Log errors and unexpected CLI exits at `Error` level with full context | High | |
| LG-007 | Log cancellation events (operation and session) at `Information` level | Medium | |
| LG-008 | Never log environment variable values — log key names only | High | EC-005 — security requirement |
| LG-009 | Use `LoggerMessage.Define` (source-generated logging) for high-frequency log paths | Medium | Performance best practice for .NET |
| LG-010 | Write tests asserting log messages are emitted at expected levels for key scenarios | Medium | Use `Microsoft.Extensions.Logging.Testing` or equivalent |
