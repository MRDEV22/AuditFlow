# Lab 08 - Performance, Concurrency, and Ambiguous Requirements

**Time limit:** 55 minutes

## Initial request

> Make the audit dashboard faster and safe when two users edit the same audit.

Before coding, ask clarifying questions and state the measurable behavior you will target.

## Confirmed behavior after clarification

- Preserve the current dashboard row shape and ordering.
- Eliminate the per-row owner lookup on the read path by using the available projected query boundary.
- Preserve cancellation.
- The update request contains an expected version.
- A stale version must not overwrite a newer update.
- Map a stale version to `409 Conflict` using a stable response.
- Do not add caching or database locks.

## Constraints

- No database redesign.
- No speculative micro-optimization.
- No cache unless evidence demonstrates a separate need.
- Keep the current in-memory adapter; it simulates the query/concurrency boundary.

## Recommended first Codex prompt

```text
Analyze the dashboard read and title-update paths. Do not edit. Start with clarifying questions. Identify confirmed repeated-I/O behavior and the existing projected query option. Trace how the supplied version is handled and propose the smallest optimistic-concurrency change, including tests and stable 409 mapping.
```

## Acceptance criteria

- Your opening questions define target behavior and conflict semantics.
- Read path uses the projected/batched repository method.
- A test proves no per-row owner lookup occurs.
- The client version reaches the repository.
- A stale update returns conflict and does not overwrite data.
- A valid update still succeeds and returns the new version.
- You provide a concrete measurement plan for a real EF Core implementation.

## Interview interruption at minute 35

> Would Redis make this endpoint faster?

Explain why the confirmed N+1 issue should be removed before adding cache invalidation and operational complexity.

## Likely follow-up questions

- How would you measure query-count and latency improvement?
- Why optimistic rather than pessimistic concurrency?
- What should the client do after receiving 409?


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
