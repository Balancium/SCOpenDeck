# Credits

## OpenDeck

SCOpenDeck is designed to run with **OpenDeck**, an open-source Stream Deck application for Linux and other platforms.

OpenDeck project:

[nekename/OpenDeck](https://github.com/nekename/OpenDeck)

OpenDeck provides the host environment used to load and run SCOpenDeck.

---

## NAudio

Audio playback in SCOpenDeck uses components from the **NAudio** project.

NAudio provides the audio abstractions used by SCOpenDeck, including the Linux ALSA output implementation and audio processing components used by the plugin.

[NAudio](https://github.com/naudio/NAudio)

---

## Star Citizen Linux User Group

Development and testing of SCOpenDeck has been performed with Star Citizen installed through the community **LUG Helper**.

The Star Citizen Linux community and its tools make running and managing Star Citizen on Linux significantly easier.

[starcitizen-lug/lug-helper](https://github.com/starcitizen-lug/lug-helper)

---

Star Citizen OpenDeck is based on the work of the developers and open-source projects that made the original SCStreamDeck plugin and this Linux/OpenDeck port possible.

## SCStreamDeck Project History

Star Citizen OpenDeck is built on the work of several developers who have maintained and expanded the Star Citizen Stream Deck project over time.

### Original Project — mhwlng

The original Star Citizen Stream Deck project was created by **mhwlng**:

[mhwlng/streamdeck-starcitizen](https://github.com/mhwlng/streamdeck-starcitizen)

This project established the original foundation for controlling Star Citizen through Stream Deck hardware.

### Jarex985

Development was later continued by **Jarex985**, who took over the project and expanded and improved upon the original implementation:

[Jarex985/SCStreamDeck](https://github.com/Jarex985/SCStreamDeck)

Jarex's version became the foundation for the later SCStreamDeck releases on which Star Citizen OpenDeck is based.

### ROBdk97

**ROBdk97** later continued maintaining Jarex's version while Jarex was unavailable:

[ROBdk97/SCStreamDeck](https://github.com/ROBdk97/SCStreamDeck)

ROB's contributions include.

-   Adding Stream Deck dial support.
-   A simplified installation process.
-   Additional features and general improvements.
-   Continued updates and maintenance of Jarex's version.

Star Citizen OpenDeck is currently based on ROBdk97's continuation of SCStreamDeck and therefore includes work originating from **mhwlng**, **Jarex985**, **ROBdk97**, and other contributors to those projects.

---

## Star Citizen OpenDeck

The Linux/OpenDeck port is maintained by **Balancium**.

Project repository:

[Balancium/SCOpenDeck](https://github.com/Balancium/SCOpenDeck)

The SCOpenDeck port adds and adapts functionality required to run the plugin natively on Linux with OpenDeck, including:

-   Native Linux keyboard and mouse input through `/dev/uinput`.
-   Linux key-code translation and input handling.
-   OpenDeck-compatible plugin packaging and identifiers.
-   Linux Star Citizen installation detection through Wine prefixes.
-   Manual Linux `Data.p4k` path overrides.

The goal of SCOpenDeck is to preserve the functionality and design of the original project while making it usable in a native Linux/OpenDeck environment.

---

## Contributors

Thank you to everyone who has contributed to the original SCStreamDeck project, OpenDeck, NAudio, libsndfile, the Star Citizen Linux community, and the other open-source projects on which SCOpenDeck depends.

Contributions, testing, bug reports, documentation improvements, and compatibility reports for Star Citizen OpenDeck are appreciated.

See the project's GitHub repository for the current contributor history:

[Balancium/SCOpenDeck](https://github.com/Balancium/SCOpenDeck)

---

## Disclaimer

Star Citizen OpenDeck is an independent community project.

It is not affiliated with, endorsed by, or sponsored by Cloud Imperium Games, Roberts Space Industries, or Elgato.

Star Citizen OpenDeck is designed for use with the open-source OpenDeck project but is maintained independently.

Star Citizen and related names and trademarks belong to their respective owners.