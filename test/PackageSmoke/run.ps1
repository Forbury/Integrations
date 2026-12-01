# Builds the Forbury.Integrations nupkg, installs it into a consumer app, fails on any known
# vulnerable dependency, then calls the API through it against a local stub.
$ErrorActionPreference = 'Stop'
$root = Resolve-Path "$PSScriptRoot/../.."

# Clearing bin/Release leaves the one nupkg the floating reference can pick.
Remove-Item -Recurse -Force "$root/src/Forbury.Integrations/bin/Release", "$PSScriptRoot/bin", "$PSScriptRoot/obj" -ErrorAction SilentlyContinue

dotnet build "$root/src/Forbury.Integrations/Forbury.Integrations.csproj" -c Release
if ($LASTEXITCODE) { exit $LASTEXITCODE }

dotnet build "$PSScriptRoot/PackageSmoke.csproj" -c Release
if ($LASTEXITCODE) { exit $LASTEXITCODE }

dotnet run --project "$PSScriptRoot/PackageSmoke.csproj" -c Release --no-build
if ($LASTEXITCODE) { exit $LASTEXITCODE }
