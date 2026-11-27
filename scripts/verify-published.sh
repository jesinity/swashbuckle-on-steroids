#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
dotnet_bin="${DOTNET:-dotnet}"
if [[ "$dotnet_bin" != /* ]]; then dotnet_bin="$(command -v "$dotnet_bin")"; fi
port="${PORT:-5087}"
run_dir="$(mktemp -d)"
app_pid=""
cleanup() {
  if [[ -n "$app_pid" ]]; then kill "$app_pid" 2>/dev/null || true; wait "$app_pid" 2>/dev/null || true; fi
  rm -rf "$run_dir"
}
trap cleanup EXIT
cd "$repo"
"$dotnet_bin" publish src/Jesinity.SwashBuckleOnSteroids -c Release -o artifacts/publish
cd "$run_dir"
ASPNETCORE_URLS="http://127.0.0.1:$port" ASPNETCORE_ENVIRONMENT=Production \
  "$dotnet_bin" "$repo/artifacts/publish/Jesinity.SwashBuckleOnSteroids.dll" >app.log 2>&1 &
app_pid=$!
ready=false
for attempt in {1..60}; do
  if ! kill -0 "$app_pid" 2>/dev/null; then cat app.log; exit 1; fi
  if curl -fsS "http://127.0.0.1:$port/swagger/v1/swagger.json" -o openapi.json 2>/dev/null; then ready=true; break; fi
  sleep 0.25
done
if [[ "$ready" != true ]]; then cat app.log; exit 1; fi
curl -fsS "http://127.0.0.1:$port/swagger/index.html" -o ui.html
curl -fsS "http://127.0.0.1:$port/docs-assets/work-order-flow.png" -o flow.png
curl -fsS "http://127.0.0.1:$port/docs-assets/swagger-theme.css" -o theme.css
curl -fsS "http://127.0.0.1:$port/api/work-orders" -o orders.json
python3 - <<'PY'
import json
from pathlib import Path
spec=json.loads(Path('openapi.json').read_text())
assert '/docs-assets/work-order-flow.png' in spec['info']['description']
post=spec['paths']['/api/work-orders']['post']
assert '/docs-assets/work-order-flow.png' in post['description']
assert len(post['requestBody']['content']['application/json']['examples'])==2
assert spec['components']['schemas']['ApiProblemDetails']['additionalProperties'] is False
for path in spec['paths'].values():
    for operation in path.values():
        assert '```sh' in operation['description']
        assert operation['summary']
        assert operation['responses']['500']['content']['application/problem+json']['example']['code']=='internal_error'
assert Path('flow.png').read_bytes().startswith(b'\x89PNG\r\n\x1a\n')
assert 'swagger-theme.css' in Path('ui.html').read_text()
assert '.swagger-ui' in Path('theme.css').read_text()
assert json.loads(Path('orders.json').read_text())[0]['vehicleId']=='VAN-042'
print('Published smoke passed: HTTP API, OpenAPI, Markdown, examples, CSS and PNG from outside the source tree.')
PY
cp openapi.json "$repo/artifacts/openapi.json"
