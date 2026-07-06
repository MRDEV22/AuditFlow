# Lab 04 - Improve Unit Tests for a Service

**Time limit:** 35 minutes

## Business context

`RiskScoreService` has one brittle test that asserts dependency call order, but the suite does not prove missing-data behavior, downstream failure behavior, or cancellation propagation.

## Requirement

Replace or supplement the tests so they prove observable service behavior for:

1. Valid input and returned score.
2. Missing risk data.
3. Downstream gateway failure.
4. Cancellation.

## Constraints

- Do not rewrite production code unless a concrete testability defect is demonstrated.
- Use xUnit and the repository's existing NSubstitute dependency.
- Do not use real network calls, sleeps, or private-method tests.
- Do not assert log message text.

## Recommended first Codex prompt

```text
Review RiskScoreService and its tests for brittleness and behavior coverage. Do not edit. Propose the smallest deterministic test set covering success, missing data, downstream failure, and cancellation. Explain which existing assertion should be removed and how to prove CancellationToken propagation.
```

## Acceptance criteria

- Tests are deterministic, isolated, and named by scenario and expected outcome.
- Assertions focus on returned behavior and true boundary interactions.
- At least one failure path is explicit.
- Cancellation propagation is proven or professionally justified.
- Production changes, if any, are minimal and evidence-driven.

## Interview interruption at minute 20

> Would you mock the service under test so the test is faster?

Explain the boundary between a unit test double and the actual subject under test.

## Likely follow-up questions

- Which test gives the most confidence and why?
- Would you mock EF Core's `DbContext`?
- How do you distinguish cancellation from a timeout?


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
