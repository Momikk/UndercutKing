<p align="center">
  <img src="images/icon.png" alt="UndercutKing icon" width="128" />
</p>

<h1 align="center">UndercutKing</h1>

<p align="center">A Dalamud plugin that helps you spot undercut retainer listings in FFXIV.</p>

<p align="center"><strong>Current version: 0.1.4.1</strong></p>

<p align="center">
  <a href="CHANGELOG.md">Changelog</a> · <a href="docs/ipc.md">Plugin IPC</a> · <a href="README.md">中文 README</a>
</p>

## Features

- Highlight undercut retainer listings
- Show the number of undercut listings in the retainer list and server info bar
- Highlight inventory items that match the current retainer’s listings, except Magitek Repair Materials
- Mark inventory items you have in both NQ and HQ
- Automatically fetch market prices from Universalis
- Automatically retry in-game market searches when rate-limited
- Automatically limit the frame rate when the game is in the background
- Pause 3D rendering when minimized or hidden in the system tray and resume it on restore. Enabled by default, with a switch under Background FPS

Use `/uking` or `/undercutking` to toggle the window.

## Installation

1. Open Dalamud settings with `/xlsettings` and find the third-party plugin repository settings.
2. Add the repository URL below, enable it, and save your settings.

   ```text
   https://raw.githubusercontent.com/Momikk/DalamudPlugins/main/pluginmaster.json
   ```

3. Open the plugin installer with `/xlplugins`, search for **UndercutKing** or **压价之王**, then install and enable it.

## Feedback

If you run into a problem, feel free to open an issue on [GitHub Issues](https://github.com/Momikk/UndercutKing/issues).

## Project Notice

UndercutKing is a free, open-source community plugin for FINAL FANTASY XIV, developed independently of Square Enix, Shengqu Games, and the official FFXIV team.

## License

Copyright (C) 2026 Momikk. Original contributors retain copyright to their contributions.

This project is licensed under the **GNU Affero General Public License v3.0 or later (AGPL-3.0-or-later)**. See [LICENSE.md](LICENSE.md) for the full terms.

See [NOTICE](NOTICE.md) for source attribution, modifications, and third-party licenses.
