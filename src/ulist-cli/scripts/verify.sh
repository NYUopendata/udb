#!/usr/bin/env bash
set -euo pipefail
ulist_root="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ulist_root"
python3 tests/IPWeb.Ulist.LegacyOracle/generate_projection_oracle.py --check
dotnet restore IPWeb.Ulist.slnx --locked-mode
dotnet build IPWeb.Ulist.slnx --no-restore -c Release
dotnet test IPWeb.Ulist.slnx --no-build --no-restore -c Release
rm -rf -- "$ulist_root/artifacts/publish"
dotnet publish src/IPWeb.Ulist.Cli/IPWeb.Ulist.Cli.csproj --no-build --no-restore -c Release -o artifacts/publish
