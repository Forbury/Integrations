# Builds the Forbury.Integrations nupkg, installs it into a consumer app, fails on any known
# vulnerable dependency, then calls the API through it against a local stub on each framework.
$ErrorActionPreference = 'Stop'
$root = Resolve-Path "$PSScriptRoot/../.."

# Clearing bin/Release leaves the one nupkg the floating reference can pick.
Remove-Item -Recurse -Force "$root/src/Forbury.Integrations/bin/Release", "$PSScriptRoot/bin", "$PSScriptRoot/obj" -ErrorAction SilentlyContinue

dotnet build "$root/src/Forbury.Integrations/Forbury.Integrations.csproj" -c Release
if ($LASTEXITCODE) { exit $LASTEXITCODE }

dotnet build "$PSScriptRoot/PackageSmoke.csproj" -c Release
if ($LASTEXITCODE) { exit $LASTEXITCODE }

$frameworks = @('net8.0', 'net10.0')
if ($env:OS -eq 'Windows_NT') { $frameworks = @('net48') + $frameworks }
foreach ($tfm in $frameworks) {
    dotnet run --project "$PSScriptRoot/PackageSmoke.csproj" -c Release --no-build -f $tfm
    if ($LASTEXITCODE) { exit $LASTEXITCODE }
}
