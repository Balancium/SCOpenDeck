# Troubleshooting

This page covers common problems that may occur when using Star Citizen OpenDeck.

SCOpenDeck is still in active development, and additional Linux distributions, OpenDeck configurations, and Wine environments may behave differently from the currently tested environment.

## SCOpenDeck Does Not Appear in OpenDeck

If SCOpenDeck does not appear in the OpenDeck action list after installation:

1.  Verify that the extracted plugin folder is inside the OpenDeck plugin directory.
2.  Confirm that the plugin folder is named:

```text
io.github.balancium.scopendeck.sdPlugin
```

3.  Confirm that the plugin files are directly inside that folder and were not extracted into an additional nested directory.
4.  Completely restart OpenDeck.

---

## Control Panel Remains on the Loading Indicator

If the Control Panel opens but remains on the loading indicator, first verify that the SCOpenDeck plugin process started successfully.

When using the OpenDeck Flatpak, also confirm that OpenDeck has permission to access:

-   Your Star Citizen installation.
-   `/dev/uinput`.
-   The host audio system.

Restart OpenDeck after changing Flatpak permissions.

---

## Star Citizen Is Not Detected

SCOpenDeck must locate a valid Star Citizen installation before it can load Star Citizen functions.

Open the **SCOpenDeck Control Panel** and check whether a valid channel is shown.

A successfully detected installation should appear similar to:

```text
LIVE - Auto
```

If no installation is detected, verify that:

-   Star Citizen is installed inside a Wine prefix.
-   OpenDeck has filesystem access to the Wine prefix.
-   The expected Star Citizen directory exists.
-   The selected channel contains a valid `Data.p4k`.

A typical installation may resemble:

```text
/home/user/Games/star-citizen/drive_c/Program Files/Roberts Space Industries/StarCitizen/LIVE/Data.p4k
```

### Using a Manual Override

If automatic detection does not work, enter the complete absolute path to the channel's `Data.p4k` in the Control Panel and press **Enter**.

When accepted, the channel should change to:

```text
LIVE - Custom
```

See the Configuration page for additional information about manual overrides.

---

## Selecting `Data.p4k` With FILE Does Not Work

In the currently tested OpenDeck Flatpak environment, the browser-based file picker may only provide the filename rather than the complete host filesystem path.

For example, selecting:

```text
/home/user/Games/star-citizen/drive_c/Program Files/Roberts Space Industries/StarCitizen/LIVE/Data.p4k
```

may result in only:

```text
Data.p4k
```

appearing in the field.

SCOpenDeck requires the complete absolute path.

Replace the filename with the full Linux path and press **Enter**.

For example:

```text
/home/user/Games/star-citizen/drive_c/Program Files/Roberts Space Industries/StarCitizen/LIVE/Data.p4k
```

If the path is valid, the channel should display `Custom`.

---

## Function Dropdown Is Empty or Does Not Load

Adaptive Key, Toggle Key, and Adaptive Dial require a valid Star Citizen installation before their function lists can be loaded.

Check the Control Panel first.

At least one valid channel should appear as either:

```text
LIVE - Auto
```

or:

```text
LIVE - Custom
```

If no valid installation is available, correct the installation path or configure a manual `Data.p4k` override.

After correcting the installation, reopen the action's Property Inspector if necessary.

---

## Stream Deck Button Does Not Work In-Game

SCOpenDeck generates keyboard and mouse input through Linux `/dev/uinput`.

If the action is configured correctly but pressing the Stream Deck button does nothing in Star Citizen, check access to `/dev/uinput`.

The current user must be able to read from and write to `/dev/uinput`.

When OpenDeck is installed through Flatpak, `/dev/uinput` must also be accessible from inside the Flatpak sandbox.

You can check this with:

!!! note

The exact method used to grant `/dev/uinput` access may depend on the Linux distribution and system configuration.

SCOpenDeck has been tested with working `/dev/uinput` access on Bazzite.


---

## Button Works Outside Star Citizen but Not In-Game

If generated input works in another application but not in Star Citizen:

-   Confirm that Star Citizen is focused when testing.
-   Verify that the selected Star Citizen function corresponds to the expected in-game binding.
-   Check whether the binding has been changed inside Star Citizen.
-   Try the force redetection button.
-   Restart Star Citizen after making major input or Wine configuration changes.

---

## Custom Click Sound Does Not Play

Custom click sounds require:

-   A valid absolute file path.
-   OpenDeck filesystem access to the audio file.
-   Access to the host audio system.
-   A supported audio format(.wav).

### Use the Complete Path

The sound field must contain the complete absolute Linux path.

For example:

```text
/home/user/Sounds/click.wav
```

A value such as:

```text
click.wav
```

may not be sufficient.

If the FILE button only inserts the filename, manually paste the complete path and press **Enter**.

---

## MP3 Click Sounds Do Not Play

MP3 custom click sounds are currently **not supported in the tested Linux/OpenDeck environment**.

Use a WAV file instead.

For example:

```text
/home/user/Sounds/click.wav
```

WAV playback has been tested and confirmed to work.

Support for additional audio formats may be added in a future release.

---

## Custom Sound Path Disappears

If a custom sound path disappears after being entered, verify that:

-   The file still exists.
-   The full absolute path was entered.
-   OpenDeck can access that location.

SCOpenDeck checks whether the configured sound file exists before attempting playback.

---

## Manual `Data.p4k` Override Is Rejected

A manual override must point directly to a valid `Data.p4k`.

Correct:

```text
/home/user/Games/star-citizen/drive_c/Program Files/Roberts Space Industries/StarCitizen/LIVE/Data.p4k
```

Incorrect:

```text
/home/user/Games/star-citizen/
```

Incorrect:

```text
Data.p4k
```

After entering the complete path, press **Enter**.

A valid manual override should cause the channel to display:

```text
LIVE - Custom
```
---

## Still Having Problems?

When reporting an issue, include as much of the following information as possible:

-   Linux distribution and version.
-   CPU architecture.
-   OpenDeck version and installation method.
-   SCOpenDeck version.
-   Star Citizen channel.
-   How Star Citizen was installed.
-   Wine prefix location.
-   Whether automatic detection or a manual `Data.p4k` override is being used.
-   Whether `/dev/uinput` is readable and writable from OpenDeck.
-   Whether the issue also occurs after restarting OpenDeck.

Do not include passwords, account credentials, authentication tokens, or other sensitive information when submitting logs or issue reports.