#!/bin/bash

PLUGIN_DIR="$(cd -- "$(dirname -- "$0")" && pwd)"

export SCOPENDECK_STAR_CITIZEN_ROOT="/home/Balance/Games/star-citizen/drive_c/Program Files/Roberts Space Industries/StarCitizen"

exec "$PLUGIN_DIR/io.github.balancium.scopendeck" "$@"
