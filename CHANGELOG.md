# CarboRustxt Changelog

Rust Carbon Chat Customisation. Development history and release changes.

## v1.2.11 - 2027-01-01

- Consolidated the alpha functionality into the release build.
- Updated the plug-in version and documentation to v1.2.11.
- Added the README and CHANGELOG documentation.

## v0.0.6 - 2027-01-01

- Added native authorisation-level detection for admin, moderator and normal player name colours.
- Added independent configuration of global player chat text, SERVER label and server message text colours.
- Added custom server, admin, moderator and player emojis using Rust's native server emoji system.
- Added personal emoji assignments by online player name or SteamID64, with an optional descriptive player name.
- Implemented personal emoji precedence and fallback to the player's role emoji when a personal assignment is removed.
- Preserved native player avatars and the Rust server icon.
- Added the master switch to disable and restore custom chat formatting without resetting individual settings.
- Added owner/admin console and RCON configuration commands with immediate JSON persistence.
- Added strict six-digit hexadecimal validation, including a distinct error for partial hex codes.
- Added emoji filename and file existence validation when assigning custom emojis.
- Added daily UTC configuration audit logs with SET entries, including in-game owner/admin, RCON and server console identification.
- Corrected Harmony and ConsoleSystem.Arg compatibility issues during Carbon compilation.
- Corrected native server chat packet handling so server label colours, message colours and emojis are applied to announcements.
- Revised master switch validation feedback and removed trailing full stops from console output.

## v0.0.1 - 2026-12-31

- Initial global chat text colour proof of concept for RustDedicated using the Carbon framework.
