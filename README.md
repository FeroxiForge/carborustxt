# CarboRustxt

Rust Carbon Chat Customisation. A lightweight Carbon plugin for configuring server labels, admin/moderator/player name colours, server message and global chat text colours, custom emojis, and delayed onjoin messages with optional recurring server announcements on RustDedicated servers.

Rust server owners and admins can use `CarboRustxt` to set custom coloured text and emojis in global chat for aesthetic purposes, configure onjoin messages and recurring announcements, and log successfully saved configuration commands.  

Created by [Feroxi Forge](https://rust.penthux.net), for customising in-game global chat and server messages on public game servers, it is now shared with the wider Rust server owner/admin community.

*Note: [Rust](https://rust.facepunch.com/) is the multiplayer survival game by Facepunch Studios, not the Rust programming language.*

## Contents

- [Features](#features)
- [Requirements](#requirements)
- [Directory Layout](#directory-layout)
- [Download](#download)
- [Installation](#installation)
- [Configuration](#configuration)
  - [Authorisation](#authorisation)
  - [Saving Configuration](#saving-configuration)
  - [Default Settings](#default-settings)
  - [Hexadecimal Colour Codes](#hexadecimal-colour-codes)
  - [Server Custom Emojis](#server-custom-emojis)
  - [Master Setting](#master-setting)
- [Server Settings](#server-settings)
  - [Server Label Colour](#server-label-colour)
  - [Server Message Text Colour](#server-message-text-colour)
  - [Server Emoji](#server-emoji)
  - [Remove Server Emoji](#remove-server-emoji)
  - [Server Onjoin Message](#server-onjoin-message)
  - [Server Onjoin Delay](#server-onjoin-delay)
  - [Server Onjoin Repeat](#server-onjoin-repeat)
  - [Remove Server Onjoin Message](#remove-server-onjoin-message)
  - [Reset Server Onjoin Settings](#reset-server-onjoin-settings)
  - [Native Server MOTD](#native-server-motd)
- [User Settings](#user-settings)
  - [Command Aliases](#command-aliases)
  - [User Name Colours](#user-name-colours)
  - [Global Chat Text Colour](#global-chat-text-colour)
  - [Role-based Custom Emojis](#role-based-custom-emojis)
  - [Remove Role-based Custom Emojis](#remove-role-based-custom-emojis)
  - [Personal Custom Emojis](#personal-custom-emojis)
  - [Remove Personal Custom Emojis](#remove-personal-custom-emojis)
- [Configuration Logs](#configuration-logs)
- [Troubleshooting](#troubleshooting)
- [ChangeLog](#changelog)
- [Licence](#licence)

## Features

- Independent name colours for admins, moderators and normal players.
- A shared text colour for global player chat.
- Independent colours for the Rust server label and server messages.
- Custom emojis for server messages, admins, moderators and normal players based on authLevel (2 = Owner, 1 = Moderator, 0 = Normal Player).
- Personal emojis assigned to individual players, taking precedence over their role emoji.
- Configurable onjoin messages sent to individual players after connecting, with a custom delay.
- Optional recurring broadcasts of the onjoin message to all connected players.
- Native Rust authorisation levels, with no additional permissions to configure.
- A master on/off setting to enable or disable all `carborustxt` chat customisation.
- Immediate configuration changes via the F1 console, server console, or RCON.
- Daily timestamped configuration audit logs.

`CarboRustxt` preserves native Steam avatars and the Rust server icon. It modifies global player chat and native server chat announcements (e.g. messages sent using `say`), not team or local chat. It also provides its own onjoin messages and recurring server announcements, independently of Rust's native MOTD. 

`CarboRustxt` doesn't change Rust game mechanics or any intended gameplay. Nor does it log player activity or conversations.

## Requirements

A RustDedicated server running the [Carbon](https://carbonmod.gg/) framework. No additional plugins are required.

## Directory Layout

**NB:** Paths are relative to the RustDedicated installation directory:

```text
carbon/
|-- plugins/
|   `-- carborustxt.cs
|-- configs/
|   `-- CarboRustxt.json
`-- carborustxt-logs/
    `-- carborustxt_config_YYYY-MM-DD.log

server/
`-- <server.identity>/
    `-- serveremoji/
```

`CarboRustxt` manages its JSON configuration and audit log directory. The `serveremoji` directory is Rust's native directory for custom emoji images. It should already exist, but if not it needs creating.

## Download

Download the files from the [CarboRustxt GitHub repository](https://github.com/FeroxiForge/carborustxt), or clone the repository:

```bash
git clone https://github.com/FeroxiForge/carborustxt.git
```

## Installation

1. Place `carborustxt.cs` in `carbon/plugins/`. There should only be one copy of the plugin in this directory.
2. Run the following commands via the server console or RCON:

```text
c.reload carborustxt
c.plugins
carborustxt
```

Confirm that `CarboRustxt` is listed and that there are no compilation errors for the plugin.

## Configuration

### Authorisation

`CarboRustxt` uses Rust's native `authLevel`:

| Auth level | Role | Can configure CarboRustxt |
| --- | --- | --- |
| 2 | Owner/Admin | Yes |
| 1 | Moderator | No |
| 0 | Normal player | No |

The `carborustxt` command is available to owners/admins through the in-game F1 console (auth level 2), the server console and RCON. No additional Carbon permissions or groups are required.

Run `carborustxt` without arguments to display the version and current settings, including the server onjoin message, delay, repeat interval and any personal emoji assignments.

### Saving Configuration

Changes made using the console command take effect immediately and are saved to `carbon/configs/CarboRustxt.json`. A successful change returns `Saved` output.

There is no requirement to run `server.writecfg`, reload `CarboRustxt` or restart the Rust server after changing a setting. If editing the JSON configuration file manually, reload `CarboRustxt` afterwards. 

```bash
c.reload carborustxt
```

**NB:** Invalid configuration values are rejected.

### Default Settings

| Setting | Default | Description |
| --- | --- | --- |
| `master` | `1` | Enable chat customisation |
| `server label` | `#FFD700` | SERVER label colour |
| `server text` | `#FFD700` | Server message text colour |
| `server emoji` | `none` | Server emoji |
| `server onjoin` | `none` | Onjoin message (disabled by default) |
| `server onjoin delay` | `180` | Delay in seconds after a player connects |
| `server onjoin repeat` | `0` | Repeat interval in minutes (0 = disabled) |
| `admin` | `#CD412B` | Admin name colour |
| `moderator` | `#55AAFF` | Moderator name colour |
| `player` | `#AAFF55` | Normal player name colour |
| `text` | `#EEEEEE` | Global player chat text colour |
| `admin emoji` | `none` | Admin emoji |
| `moderator emoji` | `none` | Moderator emoji |
| `player emoji` | `none` | Normal player emoji |

No personal emojis are assigned by default. All emoji settings are optional.

When upgrading from v1.2.11, the new onjoin settings are added to the existing JSON configuration with their default values. Existing settings are retained.

### Hexadecimal Colour Codes

Colours must use the full `#RRGGBB` format: a leading `#` followed by exactly six hexadecimal characters (0-9, A-F or a-f). Lowercase values are accepted and saved in uppercase.

Short codes such as `#EEE` aren't supported. When entering a command through a shell-based RCON client, enclose the "#RRGGBB" value in double quotes to prevent the shell from interpreting # as a comment.

### Server Custom Emojis

`CarboRustxt` uses Rust's native server emoji system. Custom emoji image files aren't included with this plugin. You need to provide these custom emoji images yourself.

Official documentation for adding Server Custom Emojis can be reviewed on Facepunch's [Rust Wiki](https://wiki.facepunch.com/rust/server-custom-emojis).

#### Image Requirements

- Maximum dimensions: 256 x 256 pixels.
- File size: less than 250 KB.
- File format: PNG or JPG. Use a 24-bit RGB or 32-bit RGBA PNG for reliable PNG compatibility. RGBA supports transparency.
- Use a filename containing only letters, digits, underscores or hyphens, for example `admin.png`.

Upload images to `server/<server.identity>/serveremoji/`, alongside the server's `cfg/` directory.

When adding, replacing or removing images in that directory, run:

```text
server.resetserveremoji
```

**NB: A plugin reload alone (i.e. `c.reload carborustxt`) doesn't refresh Rust's emoji collection.** 

Any currently connected players must reconnect (i.e. log out and back in) to be able to use any emojis that are updated while they're online. See the [official Rust custom emoji documentation](https://wiki.facepunch.com/rust/server-custom-emojis) for image requirements and client behaviour.

#### Emoji Assignment

Reference the filename without its extension, enclosed in colons. For example, `admin.png` becomes `:admin:` and `my_awesome_image-256x256.jpg` becomes `:my_awesome_image-256x256:`.

All emojis appear between the player name or SERVER label and the outputted message text. Rust's native avatar or server icon remains unchanged.

The image must exist in the `serveremoji` directory when the command is entered. `CarboRustxt` checks for a matching PNG or JPG file, but Rust handles image loading and rendering. Match the filename's case exactly.

**NB: if the emoji image doesn't already exist when it is set via `carborustxt` you will receive an error output.**

*Additional note: changing an assignment to an emoji that players can already use doesn't require them to reconnect to the Rust server.*

#### Removing an Assignment

Set the emoji value to `none` to remove an assignment. Omitting the value after `emoji`, or supplying an empty quoted value, also clears the assignment. Clearing an assignment doesn't delete the image file or change any other setting.

### Master Setting

`CarboRustxt` includes a master setting to enable/disable the plugin.

```text
carborustxt master 0
carborustxt master 1
```

Set `master` to `0` to disable `CarboRustxt` and restore native Rust chat formatting, or `1` to enable `CarboRustxt`. Disabling the plugin's customisation doesn't delete or reset individual settings. Re-enabling it restores the configured colours and emojis stored in the `CarboRustxt.json` file. While `master` is disabled, pending onjoin messages are cancelled and recurring announcements are stopped. Re-enabling it restores onjoin messaging for subsequent connections and restarts the repeat timer if configured. The native Rust MOTD is unaffected.

## Server Settings

The server label and server message text are independent of the player name and global player chat text settings.

### Server Label Colour

Set the colour of the SERVER label:

```text
carborustxt server label #CD412B
```

### Server Message Text Colour

Set the colour of server message text:

```text
carborustxt server text #EEEEEE
```

Set both server label and server message text colours simultaneously using:

```text
carborustxt server #FFD700
```

### Server Emoji

Assign a custom emoji to server messages (e.g. `my_server_icon_emoji.png`):

```text
carborustxt server emoji :my_server_icon_emoji:
```

### Remove Server Emoji

Remove the server emoji using:

```text
carborustxt server emoji none
```

### Server Onjoin Message

Configure a message to be displayed to a player after they connect to the Rust server:

```text
carborustxt server onjoin "Welcome! Please read the server rules before playing."
```

The onjoin message is sent to the connecting player only, after the configured delay. It uses the configured SERVER label colour, server message text colour and server emoji. The native Rust server icon remains unchanged. There is no need to include the SERVER label, configured server emoji or colour codes in the message text itself.

Enclose the message in double quotes so it is passed to the Rust console as a single argument. If using a shell-based RCON client that passes arguments through to the Rust console, ensure that the double quotes are preserved. For example, using RustACS:

```bash
rustacs carborustxt server onjoin '"Welcome! Please read the server rules before playing."'
```

The values `none`, `reset` and `delay` are reserved for onjoin configuration commands and cannot be used as complete message texts.

### Server Onjoin Delay

Set the delay, in seconds, between a player connecting to the Rust server and their onjoin message being sent:

```text
carborustxt server onjoin delay 10
```

The default delay is 180 seconds. The value must be a non-negative whole number of seconds. Setting the delay to `0` sends the onjoin message immediately on connection.

Changing the delay does not change the message or its repeat interval. The new delay applies to subsequent player connections, not to messages already scheduled for connected players.

**NB:** The delay is measured from the player connection event, not from when the player's client has finished loading custom server emoji images.

### Server Onjoin Repeat

Configure the onjoin message to also be broadcast to all connected players at a specified interval:

```text
carborustxt server onjoin "Welcome! Please read the server rules before playing." repeat 60
```

Using RustACS:

```bash
rustacs carborustxt server onjoin '"Welcome! Please read the server rules before playing."' repeat 60
```

In the above example, the same message will be sent individually to each player when they connect (after the configured onjoin delay), and broadcast to all connected players every 60 minutes. The repeat interval must be a positive whole number of minutes.

The repeat timer is server-wide and independent of individual player connections. It starts when the repeat configuration is applied or the plugin is initialised with repetition enabled. Changes to the message, repeat interval or master setting restart or stop the repeat timer as appropriate; changes to the delay, colours or emojis do not restart it.

To keep the onjoin message but disable its recurring broadcasts, set the message again without the `repeat` option:

```text
carborustxt server onjoin "Welcome! Please read the server rules before playing."
```

The repeat interval will then be set to `0 [disabled]`. Do not use `repeat 0`, as an explicitly supplied repeat interval must be greater than zero.

### Remove Server Onjoin Message

Remove the custom onjoin message and disable recurring broadcasts without changing the configured delay:

```text
carborustxt server onjoin none
```

### Reset Server Onjoin Settings

Remove the custom onjoin message, disable recurring broadcasts and restore the default delay of 180 seconds:

```text
carborustxt server onjoin reset
```

Neither `none` nor `reset` changes the configured server label colour, server message text colour or server emoji.

### Native Server MOTD

The native Rust `server.motd` setting is independent of the `CarboRustxt` onjoin message. The plugin does not replace or reformat the native MOTD. Server owners can retain a short native welcome message, including their own colour codes, and use the onjoin message for additional information, custom server emoji and optional recurring announcements.

For example, set the native MOTD via the Rust server console:

```text
server.motd "<color=#FFD700>SERVER</color> <color=#FFD700>Welcome to the server</color>"
server.writecfg
```

The `server.writecfg` command saves the native Rust server setting, not the `CarboRustxt` configuration. Reconnect to see the updated native MOTD. The `CarboRustxt` onjoin configuration is saved separately and does not require `server.writecfg`.

## User Settings

User settings apply to global player chat.

### Command Aliases

The following command aliases are also supported:

| Command target | Alias |
| --- | --- |
| `admin` | `owner` |
| `moderator` | `mod` |
| `player` | `user` |
| `text` | `chat` |

### User Name Colours

The role settings control name colours, not message text colours.

```text
carborustxt admin #CD412B
carborustxt moderator #55AAFF
carborustxt player #AAFF55
```

### Global Chat Text Colour

The `text` setting controls all global player chat message text colours, regardless of authorisation level.

```text
carborustxt text #EEEEEE
```

### Role-based Custom Emojis

Assign a custom emoji to admins (e.g. `admin_icon_emoji.png`):

```text
carborustxt admin emoji :admin_icon_emoji:
carborustxt owner emoji :admin_icon_emoji:
```

Assign a custom emoji to moderators (e.g. `mod_icon_emoji.png`):

```text
carborustxt moderator emoji :mod_icon_emoji:
carborustxt mod emoji :mod_icon_emoji:

```

Assign a custom emoji to normal players (e.g. `player_icon_emoji.png`):

```text
carborustxt player emoji :player_icon_emoji:
carborustxt user emoji :player_icon_emoji:
```

### Remove Role-based Custom Emojis

Remove the role emoji using:

```text
carborustxt admin emoji none
carborustxt moderator emoji none
carborustxt player emoji none
```

### Personal Custom Emojis

An individual player can be assigned an emoji irrespective of their authLevel status, based on their username and/or SteamID64.

These are the supported `CarboRustxt` command formats:

```text
carborustxt "Player-Name" emoji :custom_icon:
carborustxt 76561198000000001 emoji :custom_icon:
carborustxt 76561198000000001 "Player-Name" emoji :custom_icon:
```

Obviously, replace the example name and SteamID64 with the intended player's details.

**NOTES when Adding personal custom emojis:**
- When using a player name, the player must be online. The name must match exactly, ignoring case. Use quotation marks for names containing spaces.
- Using the player's SteamID64 allows assignment even if/when the player is offline.
- The optional quoted name after the SteamID64 is a descriptive label, not a name change.
- The SteamID64 is a unique 17-digit number assigned by Steam that's immutable, even though their Steam Profile Name (or Display Name) may change.

A personal emoji **overrides** the player's role emoji. It doesn't affect their name colour, chat text colour or Steam avatar.

### Remove Personal Custom Emojis

Remove a personal assignment with:

```text
carborustxt 76561198000000001 emoji none
```

The player will revert to the configured role-based emoji, or have no custom emoji if that authLevel has none assigned.

## Configuration Logs

`CarboRustxt` records successful configuration commands in a dedicated daily plain-text audit log:

```text
carbon/carborustxt-logs/carborustxt_config_YYYY-MM-DD.log
```

The filename date and timestamps use UTC. Each entry records the time, who issued the command and the command itself. Configuration via the in-game console includes the issuer's name and authorisation level. RCON and the local server console are identified separately.

Example entries:

```text
2027-01-01 07:18:23 Admin [authLevel=2] SET: carborustxt 76561198000000000 "Player Name" emoji :custom_icon:
2027-01-01 07:19:04 RCON SET: carborustxt admin #CD412B
2027-01-01 07:20:12 CONSOLE SET: carborustxt server text #FFD700
2027-01-01 07:21:00 RCON SET: carborustxt server onjoin "Welcome! Please read the server rules before playing." repeat 60
```

Only successfully saved configuration commands generate SET entries. This includes changes to the onjoin message, delay and repeat interval, and commands to remove or reset the onjoin settings. The actual delivery of onjoin messages and recurring announcements is not logged. Read-only status requests, rejected commands, ordinary chat messages and manual JSON edits are not recorded by this audit log.

The log records configuration changes even when `master` is disabled. If a configuration change is saved but can't be written to the audit log, `CarboRustxt` reports the logging error separately. 

`CarboRustxt` doesn't monitor or record when any custom colour text or emojis have been used.

**NB: log files and entries are generated only once `carborustxt` commands have successfully saved configuration changes on the Rust server. Status requests and rejected commands are not logged. On days where no `carborustxt` commands have been successful, there won't be any logs. If you're ever puzzled about why `carborustxt` logs may be skipping days, that's why. `Carborustxt` doesn't generate empty log files.**

## Troubleshooting

### Invalid Colour or Master Setting

```text
ERROR - invalid hex code! Use #RRGGBB
ERROR - partial hex code. Use full hex codes: #RRGGBB
ERROR - master must be 0 [disabled] or 1 [enabled]
```

Use a complete hexadecimal colour code, including the leading `#`. Use only `0` (disable) or `1` (enable) for the master switch.

### Emoji File Not Found

```text
ERROR - no emoji file found! Check the filename or upload it to the serveremoji directory
```

Check for typos in the filename and file extension. Check that the file is actually in the `serveremoji` directory and not somewhere else. Specify the emoji name without the file extension, enclosed in colons, when assigning custom emojis. For example: `this_emoji_image.png` becomes `:this_emoji_image:`

Example command:
```text
carborustxt player emoji :this_emoji_image:
```

If an emoji displays as plain text or doesn't appear, check the image format, dimensions and file size. Run `server.resetserveremoji` in the F1 Console or via RCON after changing the image files and reconnect (i.e. log out and back in) to the server. 

Example command:
```text
server.resetserveremoji
```

Also, in Rust game settings, navigate to `Options` -> `User Interface` and ensure that both `Block Emoji` and `Block Server Emoji` are disabled.

**NB:** Custom server emojis may not render immediately after a player connects. During testing of v1.3.18, the emoji shortcode initially appeared as plain text in server messages; subsequent messages displayed the image correctly after a minute or two, without the player having to use the emoji themselves. Rust handles emoji loading and rendering, not `CarboRustxt`. Allow some time before assuming that an emoji assignment has failed. Previously received messages may still display the shortcode as plain text.

### Chat Formatting Not Applied

Run `carborustxt` and confirm that `master = 1` is set. Check that the intended settings are present. Send a new global chat message or use Rust's native `say "some text to send to the server"` command to test the server output and formatting.

If `CarboRustxt` fails to load, run `c.plugins` to inspect the compilation error. Check for other chat formatting plugins - [Oxide](https://oxidemod.com) or [Carbon](https://carbonmod.gg/) framework - that may be interfering with Rust server global chat messages.

### Server Onjoin Message Not Displayed

Run `carborustxt` and confirm that `master = 1` is set and that `server onjoin` contains the intended message. Check the configured delay in seconds and reconnect to test the onjoin message. Setting a new onjoin message does not send an immediate welcome message to already connected players.

If recurring announcements are expected, check that `server onjoin repeat` is set to the intended interval in minutes, rather than `0 [disabled]`. Allow the full repeat interval to elapse. Check the server console for any reported onjoin repeat timer errors.

## ChangeLog

See the `CarboRustxt` [CHANGELOG.md](CHANGELOG.md) for development history and release changes.

## Licence

`CarboRustxt` is released under the [MIT License](LICENSE).

Copyright © 2026 Penthux.NET (rust.penthux.net)

\# F3F0     
\# 14N4<3:\*
\#EOF<\*>
