# CarboRustxt Changelog

Rust Carbon Chat Customisation. Development history and release changes.

## v1.3.18 - 2027-01-01

- Added configurable onjoin messages sent individually to players after connecting, using the configured server label colour, server message text colour and server emoji.
- Added a configurable onjoin delay in seconds, with a default value of 180 seconds.
- Added optional recurring server-wide broadcasts of the onjoin message at a configurable interval in minutes.
- Added `server onjoin none` to remove the message and disable repetition while retaining the delay, and `server onjoin reset` to restore all onjoin defaults.
- Integrated onjoin messages and recurring announcements with the master switch, status output, JSON configuration validation and persistence, and configuration audit logging.
- Added automatic migration of existing configuration files to include the new settings without resetting existing values.
- Retained the native Rust MOTD independently of the plugin's onjoin message.
- Confirmed native MOTD coexistence, onjoin messaging, recurring announcements and custom server emoji rendering during testing on the SPEX Rust server. Custom emoji rendering may be delayed after connecting.
- Updated the README and CHANGELOG documentation to reflect the new functionality.

## v1.2.11 - 2027-01-01

- Consolidated the alpha functionality into the release build.
- Updated the plug-in version and documentation to v1.2.11.
- Added README and CHANGELOG documentation.

## v0.0.8 - 2027-01-01

- Completed alpha/beta testing successfully, with fixes applied.
- Corrected Harmony and ConsoleSystem.Arg compatibility issues during Carbon compilation.
- Corrected native server chat packet handling so server label colours, message colours and emojis are applied to announcements.
- Added a distinct validation error for partial hexadecimal colour codes.
- Revised master switch validation feedback.
- Removed temporary debugging code used during testing.

## v0.0.6 - 2027-01-01

- Added native authorisation-level detection for admin, moderator and normal player name colours.
- Added independent configuration of global player chat text, SERVER label and server message text colours.
- Added custom server, admin, moderator and player emojis using Rust's native server emoji system.
- Added personal emoji assignments by online player name or SteamID64, with an optional descriptive player name.
- Implemented personal emoji precedence and fallback to the player's role emoji when a personal assignment is removed.
- Preserved native player avatars and the Rust server icon.
- Added the master switch to disable and restore custom chat formatting without resetting individual settings.
- Added owner/admin console and RCON configuration commands with immediate JSON persistence.
- Added strict six-digit hexadecimal validation.
- Added emoji filename and file existence validation when assigning custom emojis.
- Added daily UTC configuration audit logs with SET entries, including in-game owner/admin, RCON and server console identification.

## v0.0.1 - 2026-12-31

- Initial global chat text colour proof of concept for RustDedicated using the Carbon framework.
