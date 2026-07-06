# Interview Mode Protocol

Use this protocol for every timed run.

## Minute 0-5: Clarify

- Restate the requested behavior and observable outcomes.
- Ask about status codes, compatibility, authorization, idempotency, and what is explicitly out of scope.
- State your timebox and intended definition of done.

## Minute 5-15: Explore and plan

- Run the baseline build and tests.
- Trace from HTTP boundary to application service, domain rule, adapter, and tests.
- Find one analogous implementation before designing a new pattern.
- Ask Codex for a plan with **no edits** and exact files likely to change.

## Implementation

- Make one small change at a time.
- Inspect every proposed edit.
- Prefer existing conventions over introducing a new abstraction.
- Propagate cancellation and preserve error semantics.
- Add a focused test before broad cleanup.

## Final ten minutes

```bash
dotnet build AuditFlow.InterviewLabs.sln
dotnet test AuditFlow.InterviewLabs.sln
git status --short
git diff --check
git diff --stat
git diff
```

Explain:

1. Root cause or design choice.
2. Files changed and why.
3. Tests run and evidence.
4. Security, reliability, or compatibility considerations.
5. What you would improve with more time.
