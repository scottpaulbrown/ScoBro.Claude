# Feature: Environment Configuration

## Overview
Allow callers to supply environment variables that are injected into the CLI process at session creation time, enabling configuration of API keys and other CLI-level settings without polluting the host process environment.

---

## Backlog Items

| ID | Task | Priority | Notes |
|----|------|----------|-------|
| EC-001 | Add `EnvironmentVariables` dictionary to `ClaudeSessionOptions` | High | FR-011 — `IDictionary<string, string>` |
| EC-002 | Pass configured env vars to the CLI `ProcessStartInfo` at session start | High | Injected into the child process only |
| EC-003 | Decide whether configured env vars replace or merge with the host process environment | High | Document the chosen behavior |
| EC-004 | Ensure `ANTHROPIC_API_KEY` can be supplied via env var configuration (common use case) | High | Do not hardcode key handling |
| EC-005 | Ensure env vars are not logged at any level to prevent secret leakage | High | NFR-006 — log keys only, never values |
| EC-006 | Write tests verifying env vars are correctly passed to the spawned process | Medium | |
