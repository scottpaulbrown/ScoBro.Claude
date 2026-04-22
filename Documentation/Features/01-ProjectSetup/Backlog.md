# Feature: Project Setup

## Overview
Establish the solution structure, project configuration, and NuGet package metadata for `ScoBro.Claude`.

---

## Backlog Items

| ID | Task | Priority | Notes |
|----|------|----------|-------|
| PS-001 | Create .NET 10 solution (`ScoBro.Claude.sln`) | High | |
| PS-002 | Create main library project (`ScoBro.Claude`) targeting `net10.0` | High | Class library |
| PS-003 | Create unit test project (`ScoBro.Claude.Tests`) targeting `net10.0` | High | |
| PS-004 | Configure `.editorconfig` for consistent code style | Medium | |
| PS-005 | Configure NuGet package metadata in library `.csproj` (ID, description, authors, license, repository URL, tags) | High | Package ID: `ScoBro.Claude` |
| PS-006 | Add `README.md` to library project root for NuGet package description | Medium | |
| PS-007 | Configure `<PackageVersion>` starting at `0.1.0` with SemVer 0.x unstable convention | High | |
| PS-008 | Add `.gitignore` appropriate for .NET solutions | High | |
| PS-009 | Define solution folder structure (e.g., `src/`, `tests/`) | Medium | |
| PS-010 | Verify solution builds cleanly with `dotnet build` | High | |
