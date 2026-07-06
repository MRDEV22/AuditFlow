# Lab 02 - Add a New Endpoint Without Breaking Architecture

**Time limit:** 45 minutes

## Business context

Users need to mark an audit task as completed. The repository already retrieves tasks and the domain entity already owns the status transition.

## Requirement

Add `POST /api/audit-tasks/{id}/complete` with an optional JSON comment.

Expected HTTP behavior:

- `204 No Content` on a successful transition.
- `404 Not Found` when the task does not exist.
- `409 Conflict` when the task is already completed.

Example body:

```json
{ "comment": "Evidence accepted by the reviewer." }
```

## Constraints

- Reuse the existing domain transition rule.
- Do not place business rules in the controller.
- Accept and propagate `CancellationToken`.
- Do not add a database migration or package.
- Keep the HTTP boundary thin.

## Recommended first Codex prompt

```text
Trace the existing audit-task retrieval and status transition flow. Do not edit. Propose the minimum plan for POST /api/audit-tasks/{id}/complete, reusing current result/error conventions. List exact tests for 204, 404, and 409 and identify where CancellationToken must flow.
```

## Acceptance criteria

- Route and request contract match the requirement.
- The domain/application layer owns the transition.
- Cancellation is propagated to repository operations.
- Status mapping is correct and does not use generic exceptions for expected outcomes.
- Focused tests cover success, not found, and invalid transition.

## Scope change at minute 28

> Make the operation idempotent so a second request also returns 204.

Do not silently accept the change. Clarify whether this replaces the original 409 requirement, explain the trade-off, and state what you will implement within the remaining time.

## Likely follow-up questions

- Why is 409 appropriate for the original requirement?
- Where would authorization belong?
- How would you implement idempotency across retries and multiple instances?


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
