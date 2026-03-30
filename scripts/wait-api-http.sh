#!/usr/bin/env bash
# Waits until the local API responds on GET /health/live (matches http launch profile).
set -e
uri="http://localhost:5249/health/live"
deadline=$((SECONDS + 300))
while [ "${SECONDS}" -lt "${deadline}" ]; do
  if curl -sf "${uri}" >/dev/null; then
    echo "API is ready (health/live returned 200)."
    exit 0
  fi
  sleep 2
done
echo "Timed out waiting for API at ${uri}" >&2
exit 1
