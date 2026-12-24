#!/usr/bin/env bash
# Runs every check that works without Unity. Needs only the .NET 8 SDK and nuget.org.
set -euo pipefail
cd "$(dirname "$0")/.."
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1

echo "== Rules and content"
dotnet test tests/Core.Tests -v quiet
if [ -d tests/UnityCompile ]; then
  echo "== Unity scripts compile against stubs (does not prove they work in Unity)"
  dotnet build tests/UnityCompile/Player -v quiet
  dotnet build tests/UnityCompile/Editor -v quiet
fi
