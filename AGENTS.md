# Repository Instructions for AI Coding Agents

## Goal

Help the candidate solve exactly one selected laboratory while preserving existing behavior and demonstrating senior engineering judgment.

## Required behavior

1. Begin by inspecting the relevant request path and existing tests.
2. Before editing, provide a concise plan with confirmed evidence, likely files, tests, and risks.
3. Prefer existing architecture and conventions over new patterns.
4. Keep changes minimal and scoped to the selected laboratory.
5. Propagate `CancellationToken` through asynchronous boundaries.
6. Treat external-service and AI output as untrusted.
7. Never log note content, finding text, raw prompts, raw model output, secrets, or tokens.
8. Add focused tests for observable behavior.
9. Run build/tests and review the final diff.

## Prohibited behavior

- Do not solve unrelated laboratories.
- Do not add packages without an explicit requirement.
- Do not reorganize folders or perform repository-wide refactors.
- Do not change public contracts unless required by the selected lab.
- Do not hide expected outcomes behind catch-all exceptions.
- Do not use null-forgiving operators as a substitute for evidence.

## Verification

```bash
dotnet build AuditFlow.InterviewLabs.sln
dotnet test AuditFlow.InterviewLabs.sln
git diff --check
git diff --stat
git diff
```
