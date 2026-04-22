# Feature: Streaming

## Overview
Expose CLI output back to the caller in real time at a configurable granularity, as well as a non-streaming mode that awaits the full response before returning.

---

## Backlog Items

| ID | Task | Priority | Notes |
|----|------|----------|-------|
| ST-001 | Spike: determine exact output format of Claude Code CLI (JSON stream, plain text, SSE) | High | OQ-001 — drives parsing strategy |
| ST-002 | Implement non-streaming `SendAsync` method returning a completed `ClaudeResult` | High | FR-004 |
| ST-003 | Implement streaming `StreamAsync` method returning `IAsyncEnumerable<ClaudeStreamEvent>` | High | FR-003 — caller iterates stream with `await foreach` |
| ST-004 | Define streaming granularity options (e.g., per-token, per-line, per-message-event) | High | FR-003 — configurable by caller |
| ST-005 | Expose granularity setting on `ClaudeSessionOptions` or per-request | Medium | |
| ST-006 | Ensure stdout is read asynchronously to prevent buffer deadlock | High | Critical for long responses |
| ST-007 | Ensure stderr is drained concurrently with stdout to prevent CLI process blocking | High | |
| ST-008 | Verify streaming works correctly without a TTY (container environments) | High | OQ-004 |
| ST-009 | Enforce single-request-at-a-time constraint; return an error result if a request is already in progress | High | FR-010 |
