#!/bin/sh
set -eu

dotnet publish DotNetRegexLab.csproj \
  --configuration Release \
  --output dist \
  --disable-build-servers \
  -p:UseSharedCompilation=false
