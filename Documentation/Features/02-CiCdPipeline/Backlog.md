# Feature: CI/CD Pipeline

## Overview
Automate build, test, and NuGet publish workflows so every change is validated and releases are pushed to NuGet.org without manual steps.

---

## Backlog Items

| ID | Task | Priority | Notes |
|----|------|----------|-------|
| CI-001 | Choose CI platform (e.g., GitHub Actions) | High | |
| CI-002 | Create build-and-test workflow triggered on every push and pull request | High | Runs `dotnet build` and `dotnet test` |
| CI-003 | Configure workflow to use .NET 10 SDK | High | |
| CI-004 | Add test results reporting to CI output | Medium | |
| CI-005 | Create NuGet publish workflow triggered on tagged releases (e.g., `v*`) | High | Pushes to NuGet.org |
| CI-006 | Store `NUGET_API_KEY` as a CI secret | High | Never committed to source |
| CI-007 | Configure `dotnet pack` to produce deterministic package output | Medium | |
| CI-008 | Add build status badge to `README.md` | Low | |
| CI-009 | Enforce that tests must pass before publish workflow proceeds | High | |
| CI-010 | Investigate whether containerized CI agents affect CLI-related integration tests | Medium | Related to OQ-004 |
