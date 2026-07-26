> [!Warning] "Currently Tested Enviroment"

Star Citizen OpenDeck is still in active development. The installation and configuration documented here reflect the environments that have been tested and confirmed to work.

Other Linux distributions, hardware architectures, OpenDeck versions, and Star Citizen/Wine configurations may also work, but have not yet been verified.

As additional configurations are tested and compatibility issues are identified or resolved, this documentation will be updated accordingly.

## Installation

-   Download latest SCOpenDeck plugin release [here](https://github.com/Balancium/SCOpenDeck).
-   Download latest OpenDeck from github [here](https://github.com/nekename/OpenDeck) or from flatpak if thats how you prefer.

1.  Extract downloaded SCOpenDeck plugin.
2.  Put the extracted SCOpenDeck plugin in the OpenDeck plugin directory.
3.  If OpenDeck is installed through Flatpak, complete the Flatpak setup below before starting OpenDeck.
4.  Restart OpenDeck.

## Verification

-   SCOpenDeck should apear in OpenDeck.
-   The Control Panel opens without remaining on the loading indicator.
-   Your Star Citizen installation and channel are detected.
-   Adaptive key/Toggle key opens without remaining on the loading indicator.
-   When button is pressed on the stream deck it should work in game.

### If you are using flatpak

When OpenDeck is installed through Flatpak, additional permissions are required for SCOpenDeck to access system resources outside of the Flatpak sandbox.

OpenDeck will need audio permissions.

OpenDeck will need file permissions to your star citizen dir and permissions to where your audio files are if using audio with buttons.

OpenDeck will need /dev/uinpuit permissions SCOpenDeck uses Linux /dev/uinput to generate keyboard and mouse input.

## Currently tested

-   **OS:** Bazzite
-   **Architecture:** x86\_64
-   **OpenDeck:** Flatpak installation 7.1.0
-   **Star Citizen:** Version Alpha 4.9.0 Installed through [starcitizen-lug/lug-helper](https://github.com/starcitizen-lug/lug-helper)

## Requirments

-   Read and write access to /dev/uinput for keyboard and mouse input.
-   A working Linux audio environment accessible to OpenDeck for click-sound playback.
-   OpenDeck with access to the star citizen installation.
-   Star Citizen running from a Wine prefix.

# Current audio limitation

### Custom click sounds currently support WAV files on Linux.

### MP3 playback is not currently supported in the tested OpenDeck Flatpak environment. Support for additional audio formats is planned for a future update.