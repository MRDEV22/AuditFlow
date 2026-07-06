# Lab 06 - Resilience for an External Dependency

**Time limit:** 50 minutes

## Business context

The API calls an external compliance service through a typed `HttpClient`. Transient 503 responses fail immediately and requests have no explicit bounded timeout. Only the current GET lookup is in scope.

## Requirement

Add bounded timeout/cancellation behavior and a small safe retry strategy for the GET lookup. Map final downstream failure to a stable application/API error.

## Expected policy

- Maximum two retries after the initial attempt.
- Retry 503 and 408 only.
- Small bounded delay; tests must not sleep in real time.
- Never retry caller cancellation.
- Do not retry 4xx responses other than 408.
- Do not log response bodies or sensitive identifiers.

You may implement the policy with existing framework primitives; do not add a resilience package for this exercise.

## Recommended first Codex prompt

```text
Inspect the compliance client registration and call path. Do not edit. Propose a minimal resilience design for transient GET failures, explicit timeout, and caller cancellation without adding packages. Explain which failures must not be retried, how final failure should map, and how to test attempt count without real network or real delays.
```

## Acceptance criteria

- Timeout is explicit and bounded.
- Caller cancellation stops immediately and is not converted into a retry.
- Only 503 and 408 receive bounded retries.
- A final downstream failure maps to a stable result or Problem Details response.
- Tests cover 503 then success, exhausted retries, non-retryable 400, and cancellation.
- Retry attempts are observable without sensitive logging.

## Interview interruption at minute 32

> Why not retry every `HttpRequestException` five times?

Discuss idempotency, retry amplification, latency budgets, and failure classification.

## Likely follow-up questions

- Where would a circuit breaker help?
- How would jitter be added in production?
- How would you expose retry and latency metrics?


## Definition of done

Before stopping, run:

```bash
dotnet build AuditFlow.InterviewLabs.sln
dotnet test AuditFlow.InterviewLabs.sln
git diff --check
git diff --stat
git diff
```

Then provide a two-minute English summary covering root cause/design, changed files, test evidence, risks, and deferred improvements.
