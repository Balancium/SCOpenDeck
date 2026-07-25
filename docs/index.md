# Configuration

SCOpenDeck must be able to locate a valid Star Citizen installation before Star Citizen functions can be loaded.

In most cases, SCOpenDeck will detect the installation automatically. Manual installation overrides are available through the **Control Panel** when automatic detection is unavailable or when a specific Star Citizen channel needs to use a custom installation path.

## Control Panel

Add the **SCOpenDeck Control Panel** action to a Stream Deck button and open its Property Inspector.

The Control Panel is used to:

* View detected Star Citizen channels.
* Select the Star Citizen channel used by SCOpenDeck.
* Configure manual `Data.p4k` overrides.
* Verify whether an installation was detected automatically or configured manually.
* Manage other plugin-wide configuration options.

---

## Automatic Installation Detection

SCOpenDeck attempts to locate Star Citizen automatically.

When a valid installation is detected, the corresponding channel will be shown as an automatically detected installation.

For example:

```text
LIVE - Auto
```

No manual path configuration is required when automatic detection works correctly.

SCOpenDeck currently supports automatic detection from a Star Citizen installation inside a Wine prefix.

### Environment Variables

SCOpenDeck can also use the following environment variables when locating Star Citizen.

#### `WINEPREFIX`

When `WINEPREFIX` points to the Wine prefix containing Star Citizen, SCOpenDeck can search the expected Windows installation location inside that prefix.

For example:

```text
/home/user/Games/star-citizen
```

SCOpenDeck then looks beneath the Wine prefix for the Star Citizen installation.

#### `SCOPENDECK_STAR_CITIZEN_ROOT`

`SCOPENDECK_STAR_CITIZEN_ROOT` can be used to explicitly provide the Star Citizen installation root.

Example:

```text
/home/user/Games/star-citizen/drive_c/Program Files/Roberts Space Industries/StarCitizen
```

This is an advanced option and is normally unnecessary when automatic detection already works.

---

## Star Citizen Channels

SCOpenDeck supports the following Star Citizen channels:

* `LIVE`
* `HOTFIX`
* `PTU`
* `EPTU`
* `TECH-PREVIEW`

Only channels with a valid Star Citizen installation are available for use.

A detected installation may appear as:

```text
LIVE - Auto
```

A manually configured installation appears as:

```text
LIVE - Custom
```

---

## Manual `Data.p4k` Overrides

Each Star Citizen channel can be assigned a custom `Data.p4k` path from the Control Panel.

This can be useful when:

* Automatic installation detection does not find Star Citizen.
* Multiple Star Citizen installations are present.
* A channel is stored in a non-standard location.
* A specific installation should be used instead of the automatically detected installation.

### Setting a Manual Override

1. Open the **SCOpenDeck Control Panel**.
2. Find the row for the desired Star Citizen channel.
3. Enter or paste the complete absolute path to that channel's `Data.p4k` file.
4. Press **Enter**.
5. If the path is valid, the channel should change from `Auto` to `Custom`.

For example:

```text
/home/user/Games/star-citizen/drive_c/Program Files/Roberts Space Industries/StarCitizen/LIVE/Data.p4k
```

After the override is accepted, the channel should display:

```text
LIVE - Custom
```

### Important: Full Paths Required

The manual override must contain the **complete absolute Linux path** to `Data.p4k`.

A value such as:

```text
Data.p4k
```

is not sufficient.

!!! note "OpenDeck File Picker"

In the currently tested OpenDeck Flatpak environment, the browser-based file picker may only return the selected filename instead of its complete host filesystem path.

If clicking **FILE** only places `Data.p4k` in the field, replace it with the complete absolute path and press **Enter**.

### Removing an Override

Click the **X** button beside the configured path to remove the custom override.

SCOpenDeck will attempt to return to automatic installation detection for that channel.

If automatic detection succeeds again, the channel should return to:

```text
LIVE - Auto
```

---

## Configuring Adaptive Key and Toggle Key

After a valid Star Citizen installation has been selected, **Adaptive Key** and **Toggle Key** actions can load the available Star Citizen functions.

1. Add the desired SCOpenDeck action to a Stream Deck button.
2. Open its Property Inspector.
3. Open the function dropdown.
4. Select the Star Citizen function that should be triggered by the button.

The function list is generated from the currently selected Star Citizen installation.

If the function list does not load, first verify that the Control Panel shows a valid Star Citizen channel.

---

## Configuring Adaptive Dial

Adaptive Dial can assign Star Citizen functions to the available dial interactions.

Depending on the action configuration, functions can be assigned to:

* Rotate Left
* Rotate Right
* Push

Open each function dropdown and select the desired Star Citizen action.

Only functions compatible with the corresponding input type will be shown where applicable.

---

## Custom Click Sounds

Supported actions can play a custom sound when activated.

To configure a click sound:

1. Open the action's Property Inspector.
2. Enter or paste the complete absolute path to the audio file.
3. Press **Enter**.
4. Press the Stream Deck control to test playback.

Example:

```text
/home/user/Sounds/click.wav
```

The **X** button clears the configured sound.

### Linux Audio Format Support

Custom click sounds currently support **WAV files on Linux**.

MP3 playback is not currently supported in the tested OpenDeck Flatpak environment.

!!! note "OpenDeck File Picker"


As with manual `Data.p4k` overrides, OpenDeck's file picker may provide only the filename instead of the complete filesystem path.

If this occurs, paste the complete absolute path into the field and press **Enter**.


---

## Configuration Verification

A correctly configured installation should have the following behavior:

* The Control Panel shows at least one valid Star Citizen channel.
* The selected channel displays either `Auto` or `Custom`.
* Adaptive Key and Toggle Key display Star Citizen functions in their dropdowns.
* Adaptive Dial displays functions for its configurable inputs.
* Configured Stream Deck controls trigger their assigned Star Citizen functions in-game.
* WAV click sounds play when configured with a valid absolute path.
