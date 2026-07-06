# Codex Prompts for the Timed Repository Exercise

## 1. Repository exploration without edits

```text
Do not modify files. Map the selected request from controller to application service, domain behavior, infrastructure adapter, and tests. Identify exact conventions, nullability assumptions, cancellation flow, and error mapping. Cite files and symbols. Stop after presenting evidence and a minimal plan.
```

## 2. Scope protection

```text
Implement only the acceptance-critical change for the selected lab. Before editing, list the exact files you intend to modify and explain why each is required. Do not rename, reorganize, upgrade packages, or clean unrelated code.
```

## 3. Focused tests

```text
Propose the smallest deterministic tests that prove observable behavior. Use existing xUnit/NSubstitute conventions. Avoid real network calls, sleeps, private-method tests, and assertions on incidental implementation details.
```

## 4. Compilation failure investigation

```text
Analyze this build error using the current repository and installed target framework. Do not guess an API. Locate the exact failing symbol, verify its signature from referenced code/framework usage, and propose the smallest correction. Do not change unrelated files.
```

## 5. Security and reliability review

```text
Review only the current diff for input validation, object-level authorization, sensitive-data exposure, cancellation, timeouts, retry safety, concurrency, and stable error semantics. Distinguish confirmed defects from optional production hardening. Do not edit.
```

## 6. Final skeptical review

```text
Review the current git diff as a skeptical senior engineer. Do not modify files. Check acceptance criteria, compatibility, architecture fit, test evidence, overengineering, missing edge cases, and APIs that may not compile. End with a go/no-go recommendation and the three highest-priority fixes, if any.
```
