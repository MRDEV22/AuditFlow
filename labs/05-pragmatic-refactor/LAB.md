# Lab 05 - Pragmatic SOLID Refactor in Legacy Code

**Time limit:** 45 minutes

## Business context

A legacy controller validates input, calculates a score, loads an audit, formats an email, sends it, and returns an HTTP response. Product now requires the high-risk threshold to be configurable and set to **80**.

## Requirement

Implement the threshold change while performing only the refactor necessary to make the calculation safely testable and the configuration validated.

## Required configuration behavior

- Bind a `RiskThreshold` setting with `HighRiskThreshold = 80`.
- Valid range is 1 through 100.
- Fail fast at application startup for invalid configuration.
- Preserve the endpoint route and response shape.

## Constraints

- No folder reorganization.
- No MediatR or new package.
- No interface for every class.
- No clean-architecture migration.
- No behavior changes beyond the threshold requirement.

## Recommended first Codex prompt

```text
Inspect the legacy risk controller and identify the minimum refactor needed to implement a validated configurable threshold and test boundary values. Do not edit. Separate must-change items from optional cleanup and do not propose a repository-wide architecture migration.
```

## Acceptance criteria

- Threshold 80 is configuration-driven and validated at startup.
- The score/classification decision is directly testable.
- Boundary values 79 and 80 are tested.
- Existing route, request, and response remain compatible.
- The diff is small and easy to review.

## Scope change at minute 27

> Since you are touching this controller, can you also introduce CQRS and move email to a queue?

Protect the current delivery. Explain which seam you might preserve and what you would defer.

## Likely follow-up questions

- Which SOLID principle is most relevant here?
- Why not add MediatR?
- How would you evolve this code after the interview task?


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
