#!/bin/bash
set -euo pipefail

PLUGIN_DIR="$(cd -- "$(dirname -- "$0")" && pwd)"

exec "$PLUGIN_DIR/io.github.balancium.scopendeck" "$@"
