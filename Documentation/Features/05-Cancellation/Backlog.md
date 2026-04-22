# Feature: Cancellation

## Overview
Provide two levels of cancellation: operation-level (cancels the current request, session stays open) and session-level (terminates the entire session).

---

## Backlog Items

| ID | Task | Priority | Notes |
|----|------|----------|-------|
| CA-001 | Accept a `CancellationToken` on `SendAsync` and `StreamAsync` for operation-level cancellation | High | FR-007 |
| CA-002 | On operation-level cancellation, stop reading output and return a cancelled result | High | Session must remain usable after |
| CA-003 | Decide and document whether partial output received before cancellation is surfaced or discarded | High | OQ-005 — resolve before implementation |
| CA-004 | Accept a session-level `CancellationToken` on session creation for session-level cancellation | High | FR-008 |
| CA-005 | On session-level cancellation, terminate the CLI process and mark session as disposed | High | No further requests accepted |
| CA-006 | Return a descriptive error result when an operation is attempted on a cancelled/disposed session | High | |
| CA-007 | Ensure cancellation does not leave the CLI process in a zombie state | High | |
| CA-008 | Write tests covering operation cancel → subsequent request succeeds | High | |
| CA-009 | Write tests covering session cancel → subsequent request returns error | High | |
