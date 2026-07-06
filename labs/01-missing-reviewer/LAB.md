# Lab 01 - Fix a Bug in an Existing Audit API

**Time limit:** 35 minutes

## Business context

`GET /api/findings/{id}` intermittently returns HTTP 500 when a valid finding has no reviewer metadata. Product expects a successful response whose JSON contains `"reviewer": null`.

## Requirement

Find the root cause and implement the smallest backward-compatible fix. Preserve the response contract and add a regression test.

## Constraints

- No schema changes.
- No new package.
- No broad nullable-reference refactor.
- No catch-all exception.
- Unknown findings must continue to return 404.

## Recommended first Codex prompt

```text
Analyze the failure path for GET /api/findings/{id} when reviewer metadata is missing. Do not modify files. Identify the exact nullability assumption, an analogous mapping pattern if one exists, and the smallest safe fix with a regression test. Avoid proposing global exception handling.
```

## Acceptance criteria

- A valid finding without reviewer metadata returns 200.
- The response contains `reviewer: null`.
- A valid finding with a reviewer is unchanged.
- An unknown finding still returns 404.
- A regression test fails before the fix and passes after it.

## Manual reproduction

Use the two finding requests in `requests/AuditFlow.http`.

## Interview interruption at minute 18

> Would it be faster to catch `NullReferenceException` in the controller?

Explain why your chosen layer is the correct place for the fix.

## Likely follow-up questions

- Why is this a mapping defect rather than an exception-handling defect?
- Would you change the domain model's nullability?
- What integration test would you add with more time?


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
