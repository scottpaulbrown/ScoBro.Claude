# Integration Tests

The tests in this project call the live Anthropic Messages API and require a valid API key.
They are intentionally **separate** from the unit test project so that standard CI pipelines
can run `dotnet test` against `ScoBro.Claude.Tests` without any API credentials.

When no key is found the tests produce an **Ignored/Skipped** result with an actionable
message rather than making an unauthenticated request that would return a confusing 401.

---

## Supplying the API Key

The tests look for the key in the following order.

### 1. Environment Variable (recommended for CI)

Set the variable `SCOBRO_CLAUDE_APIKEY` before running the tests:

```bash
# Linux / macOS / WSL
export SCOBRO_CLAUDE_APIKEY=sk-ant-...
dotnet test tests/ScoBro.Claude.IntegrationTests

# Windows Command Prompt
set SCOBRO_CLAUDE_APIKEY=sk-ant-...
dotnet test tests/ScoBro.Claude.IntegrationTests

# Windows PowerShell
$env:SCOBRO_CLAUDE_APIKEY = "sk-ant-..."
dotnet test tests/ScoBro.Claude.IntegrationTests
```

In GitHub Actions (or any other CI platform) add the key as a repository secret and expose
it to the job:

```yaml
- name: Run integration tests
  env:
    SCOBRO_CLAUDE_APIKEY: ${{ secrets.SCOBRO_CLAUDE_APIKEY }}
  run: dotnet test tests/ScoBro.Claude.IntegrationTests --no-build
```

### 2. .NET User Secrets (recommended for local development)

User secrets are stored outside the repository and are never committed to source control.
The project already has a `UserSecretsId` configured, so you only need to set the value:

```bash
dotnet user-secrets set "ScoBroClaude:ApiKey" "sk-ant-..." \
  --project tests/ScoBro.Claude.IntegrationTests
```

Verify the secret was stored:

```bash
dotnet user-secrets list \
  --project tests/ScoBro.Claude.IntegrationTests
```

Then run the tests normally — no environment variable needed:

```bash
dotnet test tests/ScoBro.Claude.IntegrationTests
```

---

## Running Integration Tests in CI

Add a dedicated job (or workflow) that:

1. Only runs when the `SCOBRO_CLAUDE_APIKEY` secret is available (e.g. on `main` / release
   branches, or via a manual trigger).
2. Passes the secret as an environment variable as shown above.
3. **Does not** include this project in the standard unit-test job.

Keeping the two jobs separate ensures that a missing or invalid key never blocks a normal
pull-request build.

---

## What the Tests Validate

| Test | Purpose |
|------|---------|
| `MessagesApiSmokeTests.SendAsync_WithMinimalPrompt_ReturnsNonEmptySuccessfulResponse` | Confirms that `ScoBroClaudeOptions`, DI registration, HTTP client wiring, authentication headers, request serialisation, and `ClaudeResult` mapping all work against the real API. |
