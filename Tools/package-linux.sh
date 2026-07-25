#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/.." && pwd)"

PLUGIN_ID="io.github.balancium.scopendeck"
RID="${RID:-linux-x64}"
CONFIGURATION="${CONFIGURATION:-Release}"
PACKAGE_VERSION="${PACKAGE_VERSION:-dev}"

ARTIFACTS_DIR="${ARTIFACTS_DIR:-$ROOT_DIR/artifacts}"
PACKAGE_DIR="$ARTIFACTS_DIR/$PLUGIN_ID.sdPlugin"
ARCHIVE="$ARTIFACTS_DIR/SCOpenDeck-${PACKAGE_VERSION}-${RID}.tar.gz"

rm -rf "$PACKAGE_DIR"
mkdir -p "$ARTIFACTS_DIR"

dotnet publish "$ROOT_DIR/PluginCore/PluginCore.csproj" \
    -c "$CONFIGURATION" \
    -r "$RID" \
    --self-contained true \
    -p:SignAssembly=false \
    -o "$PACKAGE_DIR"

rm -rf \
    "$PACKAGE_DIR/Images" \
    "$PACKAGE_DIR/PropertyInspector"

cp -a \
    "$ROOT_DIR/PluginCore/Images" \
    "$ROOT_DIR/PluginCore/PropertyInspector" \
    "$PACKAGE_DIR/"

rm -rf \
    "$PACKAGE_DIR/PropertyInspector/js/src" \
    "$PACKAGE_DIR/PropertyInspector/css/src"

install -m 0644 \
    "$ROOT_DIR/PluginCore/manifest.json" \
    "$PACKAGE_DIR/manifest.json"

install -m 0755 \
    "$ROOT_DIR/PluginCore/launch.sh" \
    "$PACKAGE_DIR/launch.sh"

chmod +x "$PACKAGE_DIR/$PLUGIN_ID"

python3 - "$PACKAGE_DIR/manifest.json" "$PLUGIN_ID" <<'PY'
import json
import sys

manifest_path, expected_id = sys.argv[1:3]

with open(manifest_path, encoding="utf-8") as f:
    manifest = json.load(f)

assert manifest["UUID"] == expected_id
assert manifest["CodePath"] == "launch.sh"

platforms = {item["Platform"] for item in manifest["OS"]}
assert "linux" in platforms

for action in manifest["Actions"]:
    assert action["UUID"].startswith(expected_id + ".")

print("Manifest validation passed")
PY

test -x "$PACKAGE_DIR/launch.sh"
test -x "$PACKAGE_DIR/$PLUGIN_ID"

rm -f "$ARCHIVE" "$ARCHIVE.sha256"

tar \
    -C "$ARTIFACTS_DIR" \
    -czf "$ARCHIVE" \
    "$PLUGIN_ID.sdPlugin"

(
    cd "$ARTIFACTS_DIR"
    sha256sum "$(basename "$ARCHIVE")" \
        > "$(basename "$ARCHIVE").sha256"
)

printf '\nPackage: %s\n' "$PACKAGE_DIR"
printf 'Archive: %s\n' "$ARCHIVE"
printf 'Checksum: %s.sha256\n' "$ARCHIVE"
