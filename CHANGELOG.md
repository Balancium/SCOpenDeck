# Changelog

All notable changes to **Star Citizen OpenDeck (SCOpenDeck)** will be documented in this file.

---

## [Unreleased]

---

## [1.0.0] - 2026-07-24

### Added

-   Native Linux support for OpenDeck.
-   Native keyboard and mouse input through `/dev/uinput`.
-   Linux DirectInput-to-uinput key-code translation.
-   Linux-compatible mouse button and wheel input.
-   OpenDeck-compatible plugin identity and packaging.
-   Linux launcher for OpenDeck.
-   Automatic Star Citizen installation detection through Wine prefixes.
-   Support for the `WINEPREFIX` environment variable.
-   Support for the `SCOPENDECK_STAR_CITIZEN_ROOT` environment variable.
-   Manual per-channel `Data.p4k` overrides.
-   Editable full-path fields for manual `Data.p4k` configuration.
-   Editable full-path fields for custom click sounds.
-   Linux audio playback through ALSA.
-   WAV custom click-sound playback on Linux.
-   Self-contained `linux-x64` release packaging.
-   SHA256 checksum generation for release archives.
-   Linux-specific installation, configuration, troubleshooting, support, and usage documentation.

### Changed

-   Ported the plugin from Elgato Stream Deck software integration to OpenDeck.
-   Changed the plugin identifier to `io.github.balancium.scopendeck`.
-   Changed the public project name to **Star Citizen OpenDeck**.
-   Updated plugin metadata and branding for SCOpenDeck.
-   Updated the audio implementation for Linux compatibility.
-   Updated NAudio dependencies for the Linux audio backend.
-   Adapted installation detection to Linux filesystem paths and Wine prefixes.
-   Updated path validation and path handling for Linux.
-   Updated keyboard-layout and display-mapping code to operate safely on Linux.
-   Updated Property Inspector file selection to allow complete absolute Linux paths to be entered manually.
-   Updated the Control Panel to distinguish automatically detected and manually configured installations.
-   Updated build tooling for native Linux publishing and packaging.
-   Updated documentation and project attribution to reflect the full project lineage.
-   Reduced the release package by excluding Property Inspector development source directories.

### Removed

-   Removed the obsolete `InputSimulatorPlus/WindowsInput` project.
-   Removed the WindowsInput project from the SCOpenDeck solution.
-   Removed unused legacy documentation assets and theme overrides.
-   Removed obsolete Coverlet configuration that only excluded the former WindowsInput project.
