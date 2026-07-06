# Lab 03 - Validation, Global Errors, and an Authorization Vulnerability

**Time limit:** 50 minutes

## Business context

The note-creation endpoint accepts arbitrary content, logs sensitive text, exposes exception messages, and verifies only that a caller is authenticated. User `alice` may access the demo accessible audit but not the restricted audit.

## Requirement

Add bounded validation, object-level authorization, and safe centralized Problem Details behavior without changing the current authentication mechanism.

Validation contract:

- `content` is required after trimming.
- Maximum length is 1,000 characters.
- Invalid input returns 400 with safe, actionable details.

Authorization contract:

- Use the existing audit-access abstraction.
- For this exercise, unauthorized object access returns 403.

Unexpected error contract:

- Return generic 500 Problem Details.
- Include a correlation ID.
- Do not expose exception messages, stack traces, or note content.

## Constraints

- Do not log note text.
- Do not create a custom security framework.
- Preserve the header-based demo authentication.
- Avoid catch blocks in every endpoint.

## Recommended first Codex prompt

```text
Review the note-creation path for input validation, object-level authorization, sensitive logging, and exception leakage. Do not edit. Rank confirmed findings and propose the smallest changes that align with existing middleware and services. Include tests for 400, 403, and safe 500 Problem Details.
```

## Acceptance criteria

- Empty and oversized content return 400.
- `alice` cannot add a note to the restricted audit.
- Allowed access still succeeds.
- Unexpected failures return generic Problem Details with a correlation ID.
- Sensitive note content is absent from application logs.
- Tests prove the security behavior.

## Interview interruption at minute 30

> Could we simply return 404 for every authorization failure?

Explain the information-disclosure trade-off and why consistency with product policy matters.

## Likely follow-up questions

- Why must authorization be checked server-side even if the UI hides the audit?
- Why use Problem Details?
- How do you correlate an incident without leaking sensitive details?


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
