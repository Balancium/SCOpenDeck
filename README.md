# Star Citizen OpenDeck

**Star Citizen OpenDeck (SCOpenDeck)** is a native Linux/OpenDeck port of the Star Citizen Stream Deck plugin originally developed through the `streamdeck-starcitizen` / `SCStreamDeck` community projects.

SCOpenDeck brings Star Citizen function controls, adaptive keys, toggle keys, dial support, installation detection, and plugin configuration to Linux through [OpenDeck](https://github.com/nekename/OpenDeck).

> \[!WARNING\] SCOpenDeck is still in active development. The currently documented environment has been tested and confirmed to work, but other Linux distributions, OpenDeck versions, architectures, and Wine configurations may not yet be verified.

## Features

-   **Adaptive Key**: A key that executes keybindings based on the activation mode for a given binding.
    -   *Example:* Two in-game bindings (Tap vs Hold) on `Num-` executes only the Tap function when this is the assigned function.
-   **Adaptive Dial** *(Stream Deck+)*: A dial that maps separate Star Citizen functions to rotate left, rotate right, and dial push. Rotation fires the assigned function once per tick; push respects the action's activation mode.
-   **Toggle Key**: A key that toggles between two states (e.g., landing gear up/down). Can be reset to match the current in-game state on de-sync.
-   **Control Panel Key**: A dedicated key for managing global plugin settings such as themes, preferred channel selection, per-channel installation overrides, and plugin language.
-   **Auto-Detection of Star Citizen Installation Path**: Automatically detects the installation path of Star Citizen.
-   **Multiple Channels Support**: Supports LIVE, HOTFIX, PTU, EPTU, and TECH-PREVIEW installations.
-   **Theme Support**: Themes for customizing the appearance of the plugin. Includes a template for creating your own themes!
-   **Click Sound**: Provides audio feedback on key presses with configurable sound files (.wav) through ALSA.

## Currently Tested

SCOpenDeck has currently been tested with:

-   **OS:** Bazzite
-   **Architecture:** x86\_64
-   **OpenDeck:** Flatpak installation, version 7.1.0
-   **Star Citizen:** Alpha 4.9.0
-   **Installation method:** [LUG Helper](https://github.com/starcitizen-lug/lug-helper)
-   **Environment:** Star Citizen installed inside a Wine prefix

These are the configurations currently confirmed to work and should not be interpreted as strict requirements.

## Installation

See [Install](http://localhost:37213/docs/Install.md) for installation

## Configuration

SCOpenDeck attempts to detect Star Citizen automatically.

A detected installation will appear in the Control Panel similar to:

```text
LIVE - Auto
```

Manual per-channel overrides can also be configured by entering the complete absolute Linux path to that channel's `Data.p4k`:

```text
/home/user/Games/star-citizen/drive_c/Program Files/Roberts Space Industries/StarCitizen/LIVE/Data.p4k
```

A valid manual override will appear as:

```text
LIVE - Custom
```

In the currently tested OpenDeck Flatpak environment, the browser-based file picker may provide only the selected filename rather than the complete host filesystem path. When this occurs, enter or paste the full absolute path into the field and press **Enter**.

## Custom Click Sounds

Custom click sounds currently support **WAV files on Linux**.

Enter or paste the complete absolute path to the WAV file into the sound field and press **Enter**.

Example:

```text
/home/user/Sounds/click.wav
```

MP3 custom click-sound playback is not currently supported and may be added in a future update.

## Documentation

Full documentation is available in the [`docs`](http://localhost:37213/docs/) directory.

-   [Installation](http://localhost:37213/docs/install.md)
-   [Configuration](http://localhost:37213/docs/configuration.md)
-   [Usage](http://localhost:37213/docs/usage.md)
-   [Troubleshooting](http://localhost:37213/docs/troubleshooting.md)
-   [Credits](http://localhost:37213/docs/credits.md)

Additional documentation for building and frequently asked questions is planned.

## Project History

SCOpenDeck builds on the work of several developers who have maintained and expanded the Star Citizen Stream Deck project over time.

### mhwlng

The original project was created by **mhwlng**:

[mhwlng/streamdeck-starcitizen](https://github.com/mhwlng/streamdeck-starcitizen)

### Jarex985

Development was later continued and expanded by **Jarex985**:

[Jarex985/SCStreamDeck](https://github.com/Jarex985/SCStreamDeck)

### ROBdk97

**ROBdk97** later continued maintaining and improving Jarex's version while Jarex was unavailable:

[ROBdk97/SCStreamDeck](https://github.com/ROBdk97/SCStreamDeck)

SCOpenDeck is currently based on ROBdk97's continuation of SCStreamDeck and therefore contains work originating from **mhwlng**, **Jarex985**, **ROBdk97**, and other contributors to those projects.

See [Credits](http://localhost:37213/docs/credits.md) for additional attribution.

## Linux / OpenDeck Port

The Linux/OpenDeck port is maintained by **Balancium**.

The port adds Linux-specific functionality including:

-   Native `/dev/uinput` keyboard and mouse input
-   Linux key-code mapping
-   Wine-prefix Star Citizen detection
-   Linux path handling
-   Manual Linux `Data.p4k` overrides
-   ALSA audio output
-   OpenDeck Property Inspector compatibility changes

## Known Limitations

-   Custom click sounds currently support WAV files on Linux.
-   MP3 click-sound playback is not currently supported.
-   OpenDeck's file picker may return only a filename instead of the complete host path.
-   Architectures other than x86\_64 have not yet been tested.
-   Compatibility outside the currently tested environment is still being evaluated.

## Contributing

Bug reports, compatibility reports, documentation improvements, testing, and code contributions are welcome.

See [CONTRIBUTING.md](http://localhost:37213/CONTRIBUTING.md) for contribution information.

## License

SCOpenDeck is distributed under the terms described in the repository's [LICENSE](http://localhost:37213/LICENSE) file.

## Disclaimer

Star Citizen OpenDeck is an independent community project.

It is not affiliated with, endorsed by, or sponsored by Cloud Imperium Games, Roberts Space Industries, or Elgato.

Star Citizen OpenDeck is designed for use with the open-source OpenDeck project but is maintained independently.

**Star Citizen**, **Stream Deck**, and other product names and trademarks belong to their respective owners.