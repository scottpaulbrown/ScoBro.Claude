# Feature: Configuration & Dependency Injection

## Overview
Provide a unified `ScoBroClaudeOptions` model covering both the CLI session and Messages API client, with `IConfiguration` binding and `IServiceCollection` extension methods for clean startup registration.

---

## Backlog Items

| ID | Task | Priority | Notes |
|----|------|----------|-------|
| CD-001 | Define `ScoBroClaudeOptions` as the single top-level options object | High | FR-024 — covers API key, CLI settings, Messages API defaults |
| CD-002 | Add `ClaudeSessionOptions` as a nested section within `ScoBroClaudeOptions` | High | Working directory, env vars, CLI-specific settings |
| CD-003 | Add `ClaudeMessageClientOptions` as a nested section within `ScoBroClaudeOptions` | High | Default model, system prompt, max_tokens, temperature, etc. |
| CD-004 | Implement `services.AddScoBroClaude(IConfiguration)` extension method | High | FR-025 — binds options from config and registers all services |
| CD-005 | Implement `services.AddScoBroClaude(Action<ScoBroClaudeOptions>)` overload | Medium | Fluent configuration without `IConfiguration` |
| CD-006 | Register `IClaudeMessageClient` as a scoped or singleton service | High | Determine appropriate lifetime |
| CD-007 | Register `IClaudeSessionFactory` for creating CLI sessions | High | Sessions themselves are transient/scoped per use |
| CD-008 | Validate required options (e.g., API key present) at registration time and surface clear errors | High | Fail fast rather than at runtime |
| CD-009 | Document the expected `appsettings.json` configuration shape in `README.md` | Medium | |
| CD-010 | Write unit tests verifying options binding from `IConfiguration` | Medium | |
| CD-011 | Write unit tests verifying validation errors for missing required options | Medium | |
