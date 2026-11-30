#!/usr/bin/env bash
set -euo pipefail

root="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
project="$root/DockweaveServer/src/Dockweave.API"

if [ -f "$root/.env" ]; then
  set -a
  . "$root/.env"
  set +a
fi

if ! command -v dotnet >/dev/null 2>&1; then
  echo "dotnet SDK not found" >&2
  exit 1
fi

set_secret() {
  local key="$1"
  local value="$2"
  if [ -n "$value" ]; then
    dotnet user-secrets set "$key" "$value" --project "$project" >/dev/null
    echo "set $key"
  fi
}

jwt="${Jwt__Secret:-}"
if [ -z "$jwt" ]; then
  jwt="$(openssl rand -base64 48)"
fi

set_secret "Jwt:Secret" "$jwt"
set_secret "Seed:Admin:Password" "${Seed__Admin__Password:-}"
set_secret "Seed:User:Password" "${Seed__User__Password:-}"
set_secret "Email:Password" "${Email__Password:-}"
set_secret "Routing:ApiKey" "${Routing__ApiKey:-}"
