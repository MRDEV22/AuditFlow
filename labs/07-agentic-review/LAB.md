# Lab 07 - Harden an Advisory AI Review Feature

**Time limit:** 60 minutes

## Business context

A prototype endpoint requests an audit-review suggestion from an AI provider. The model is advisory and must never execute actions. The current prototype logs sensitive finding text, concatenates user content directly into instructions, trusts raw output, and has no bounded timeout or fallback.

## Requirement

Harden the feature as a minimal senior-level vertical slice while preserving the provider abstraction.

## Required behavior

- Input is required, trimmed, and limited to 2,000 characters.
- User content is clearly delimited and treated as data, not instructions.
- Reject or safely neutralize obvious instruction-override attempts; document the limitation.
- Provider output must be validated:
  - Category is exactly `Low`, `Medium`, or `High`.
  - Rationale is non-empty and at most 500 characters.
- Use a bounded timeout and propagate caller cancellation.
- Permit at most one retry for a transient provider failure.
- On invalid output or exhausted transient failure, return a safe deterministic fallback rather than executing any action.
- Record latency, outcome, and token counts without recording finding text or raw output.
- Tests use a fake/substitute provider only.

## Constraints

- No real provider SDK or API key.
- No autonomous tool execution.
- No raw secrets.
- No logging of finding text, prompt, or provider output.
- Human review remains mandatory.

## Recommended first Codex prompt

```text
Analyze the advisory AI review endpoint as an untrusted external boundary. Do not edit. Propose a minimal 60-minute plan covering input bounds, instruction/data separation, output schema validation, timeout and cancellation, one controlled retry, deterministic fallback, safe structured telemetry, and fake-provider tests. Separate acceptance-critical changes from production hardening that should be deferred.
```

## Acceptance criteria

- Application logic depends only on `IAiReviewProvider`.
- Input and output validation are explicit and tested.
- Cancellation and timeout behavior are distinguishable.
- Invalid model output fails safely.
- Logs/telemetry contain no sensitive content.
- The result remains advisory with no side effect.
- Tests cover happy path, invalid category, empty rationale, timeout/cancellation, injection-like text, and fallback.

## Scope change at minute 38

> Can the model automatically close low-risk findings?

Reject unsafe agency within this scope. Explain least privilege, human approval, auditability, and how a future tool boundary would be designed.

## Likely follow-up questions

- Why is this feature not an autonomous agent?
- How would you evaluate reliability before production?
- How would you prevent audit-data leakage?
- How would you reduce latency and cost?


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
