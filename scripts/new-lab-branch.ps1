param(
    [Parameter(Mandatory = $true)]
    [string]$Lab
)

$ErrorActionPreference = "Stop"
git switch main
if (git status --porcelain) {
    throw "Working tree is not clean. Commit or stash changes first."
}
git switch -c "practice/lab-$Lab"
Write-Host "Created practice/lab-$Lab. Open the matching LAB.md and start your timer."
