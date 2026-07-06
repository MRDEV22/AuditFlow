#!/usr/bin/env bash
set -euo pipefail

dotnet restore AuditFlow.InterviewLabs.sln
dotnet build AuditFlow.InterviewLabs.sln --no-restore
dotnet test AuditFlow.InterviewLabs.sln --no-build
git diff --check
