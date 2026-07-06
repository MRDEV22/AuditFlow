# AuditFlow Interview Labs

A realistic .NET 8 practice repository for an **Agentic Senior Product Software Engineer** live-coding interview. The repository represents an existing audit product with eight independent feature areas. Each lab asks you to understand unfamiliar code, control Codex, make a small production-quality change, add tests, and explain the result in English.

## What this repository simulates

- An existing ASP.NET Core Web API rather than a greenfield kata.
- Layered projects: `Api`, `Application`, `Domain`, `Infrastructure`, and tests.
- Incomplete requirements, hidden risks, existing conventions, and limited time.
- Code that builds and has a small passing test suite, while still containing defects or missing behavior.
- A review process where your reasoning, scope control, testing, security, and communication matter as much as the final code.

> Persistence is intentionally in-memory so setup is fast and deterministic. The interfaces, cancellation flow, HTTP boundaries, status mapping, query shapes, and concurrency behavior mirror patterns you would encounter with EF Core and external services.

## Prerequisites

- .NET 8 SDK or a newer SDK capable of targeting `net8.0`.
- Git.
- Visual Studio Code with C# Dev Kit and Codex.

Verify your environment:

```bash
dotnet --info
dotnet --list-sdks
git --version
code --version
```

## Baseline commands

```bash
dotnet restore
dotnet build AuditFlow.InterviewLabs.sln
dotnet test AuditFlow.InterviewLabs.sln
```

Run the API:

```bash
dotnet run --project src/AuditFlow.Api
```

Then use `requests/AuditFlow.http` or Swagger/OpenAPI tooling in your preferred client.

## Recommended practice workflow

1. Keep `main` unchanged as the starter baseline.
2. Create a branch for one laboratory:

```bash
git switch -c practice/lab-01
```

3. Read only that lab's `LAB.md`.
4. Start the timer and perform a baseline build/test.
5. Use Codex in plan mode first. Do not allow edits until you have a hypothesis and a small plan.
6. Implement the minimum vertical slice, add tests, run the full suite, and inspect `git diff`.
7. Deliver a two-minute English summary and score yourself with `RUBRIC.md`.
8. Commit your attempt. To start another independent lab, return to `main` and create a new branch.

```bash
git switch main
git switch -c practice/lab-02
```

## Laboratories

| Lab | Topic | Timebox |
|---|---|---:|
| 01 | Missing optional reviewer causes HTTP 500 | 35 min |
| 02 | Add a completion endpoint without breaking architecture | 45 min |
| 03 | Validation, object-level authorization, and safe errors | 50 min |
| 04 | Replace brittle tests with behavior-focused tests | 35 min |
| 05 | Pragmatic SOLID refactor in a legacy controller | 45 min |
| 06 | Timeout, cancellation, and safe retries for an HTTP dependency | 50 min |
| 07 | Harden an advisory AI review feature | 60 min |
| 08 | Remove N+1 behavior and handle optimistic concurrency | 55 min |

Start at [`labs/README.md`](labs/README.md).

## Important rules

- Do not inspect all feature folders before beginning a timed lab.
- Do not refactor unrelated code.
- Do not add packages unless the lab explicitly requires one.
- Treat generated AI code as untrusted until you inspect, build, test, and review it.
- Preserve current contracts unless the requirement explicitly changes them.
- Never log note text, finding text, tokens, secrets, or provider payloads.

## Repository map

```text
src/
  AuditFlow.Api/             HTTP boundary, authentication, middleware, DI
  AuditFlow.Application/     Use cases, ports, DTOs, mapping
  AuditFlow.Domain/          Entities and domain rules
  AuditFlow.Infrastructure/  In-memory adapters and external-service adapters
tests/
  AuditFlow.UnitTests/       Fast behavior tests
  AuditFlow.Api.Tests/       HTTP-level tests with WebApplicationFactory
labs/                        Interview briefs, follow-ups, and rubrics
requests/                    Manual HTTP requests
scripts/                     Verification helpers
```

The repository intentionally does **not** include completed solution branches. After completing a lab, compare your implementation against the acceptance criteria and ask for a code review rather than reading an answer first.
