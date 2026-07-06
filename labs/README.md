# Laboratory Index

Each laboratory is independent. Create a new branch from `main`, read only the selected brief, and run the baseline build/tests before editing.

## Standard opening prompt for Codex

```text
Act as a senior pair programmer. First inspect only the files needed to understand this requirement. Do not modify files yet. Trace the request from the HTTP boundary through application/domain/infrastructure layers, identify existing conventions and confirmed risks, then propose a minimal implementation and test plan. Separate required changes from optional cleanup.
```

## Standard final review prompt for Codex

```text
Review the current git diff as a skeptical senior reviewer. Do not modify files. Check requirement coverage, compatibility, cancellation, error semantics, security, concurrency, unnecessary scope, and test gaps. Cite exact files and lines. Flag any API or framework usage that may not compile in this repository.
```

## Suggested order

1. Lab 01 to establish repository exploration and minimal bug fixing.
2. Lab 02 for architecture and HTTP semantics.
3. Lab 04 to strengthen test judgment.
4. Lab 03 for secure SDLC behavior.
5. Lab 06 for reliability.
6. Lab 05 for scope control and pragmatic refactoring.
7. Lab 08 for performance and concurrency.
8. Lab 07 as the final 60-minute agentic exercise.
