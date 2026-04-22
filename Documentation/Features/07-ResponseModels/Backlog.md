# Feature: Response Models

## Overview
Define the strongly typed C# models that represent Claude's output, parsed from raw CLI output. Consumers should never need to handle raw strings.

---

## Backlog Items

| ID | Task | Priority | Notes |
|----|------|----------|-------|
| RM-001 | Spike: map Claude Code CLI output schema to C# model candidates | High | OQ-001, OQ-003 — must understand CLI format first |
| RM-002 | Define `ClaudeResult` as a base result/error discriminated type | High | FR-009 — all operations return this |
| RM-003 | Define `ClaudeStreamEvent` as the per-chunk streaming model | High | FR-003, FR-012 |
| RM-004 | Define event subtypes as needed (e.g., `TextDeltaEvent`, `MessageCompleteEvent`, `ErrorEvent`) | Medium | OQ-003 — pending CLI format spike |
| RM-005 | Implement CLI stdout parser that deserializes raw output into typed models | High | FR-012 — prefer `System.Text.Json` |
| RM-006 | Define `ClaudeError` type with error code, message, and source (CLI stderr vs. library) | High | FR-009 |
| RM-007 | Ensure all models are immutable (init-only or record types) | Medium | |
| RM-008 | Do not take a dependency on `Newtonsoft.Json` — use `System.Text.Json` only | High | NFR constraints on third-party deps |
| RM-009 | Write unit tests for the parser covering well-formed and malformed CLI output | High | |
