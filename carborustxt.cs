// CarboRustxt - Rust Carbon Chat Customisation
//
// Feroxi Forge RustDedicated Carbon plugin
//
// Project URL: https://github.com/FeroxiForge/carborustxt
//
// 2026-12-31 - v0.0.1  - Iana  : initial code
// 2027-01-01 - v0.0.6  - F3F0  : added custom emojis
// 2027-01-01 - v0.0.8  - Exaga : alpha/beta testing [passed - with fixes]
// 2027-01-01 - v1.2.11 - F3F0  : release version 
// 2027-01-01 - v1.3.18 - F3F0  : added delayed onjoin and repeat messages
//
// A RustDedicated Carbon plugin for customising server labels, admin/moderator/
// player name colours, server message and global chat text colours, and custom
// server-based, role-based and personal emojis, with configuration audit logging.
// Supports delayed onjoin messages and optional recurring server announcements.
//
// ###
//
// MIT License
//
// Copyright (c) 2026 Penthux.NET (rust.penthux.net)
// 
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
// 
// The above copyright notice and this permission notice shall be included in 
// all copies or substantial portions of the Software.
// 
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.
//
// ###

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Carbon.Core;
using HarmonyLib;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Oxide.Plugins;

namespace Carbon.Plugins
{
    [Info("CarboRustxt", "FeroxiForge", "1.3.18")]
    [Description("Configurable Rust global chat colours, server emoji and onjoin messages.")]
    public class CarboRustxt : CarbonPlugin
    {
        private const string LogDirectoryName = "carborustxt-logs";
        private const string PatchId = "FeroxiForge.CarboRustxt";
        private const string MissingEmoji = "ERROR - no emoji file found! Check the filename or upload it to the serveremoji directory";
        private const string InvalidHex = "ERROR - invalid hex code! Use #RRGGBB";
        private const string PartialHex = "ERROR - partial hex code. Use full hex codes: #RRGGBB";
        private const int DefaultOnJoinDelay = 180;
        private const string OnJoinUsage = "ERROR - use carborustxt server onjoin \"Message text\" [repeat minutes], carborustxt server onjoin delay seconds, carborustxt server onjoin none or carborustxt server onjoin reset";

        private static readonly Regex HexPattern = new Regex(@"\A#[A-Fa-f0-9]{6}\z");
        private static readonly Regex PartialHexPattern = new Regex(@"\A#[A-Fa-f0-9]{1,5}\z");
        private static readonly Regex EmojiPattern = new Regex(@"\A:([A-Za-z0-9_-]+):\z");
        private static readonly Regex ServerMessagePattern =
            new Regex(@"\A<color=[^>]+>(SERVER)</color> (.*)\z", RegexOptions.Singleline);
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
        private static readonly Encoding LogEncoding = new UTF8Encoding(false);

        private static CarboRustxt instance;
        private Settings settings;
        private Harmony harmony;
        private string logDirectory;
        private Timer onJoinRepeatTimer;
        private int onJoinGeneration;

        private class PersonalEmojiSetting
        {
            public string Name = "";
            public string Emoji = "";
        }

        private class Settings
        {
            [JsonProperty("master")]
            public int Master = 1;

            [JsonProperty("admin")]
            public string Admin = "#CD412B";

            [JsonProperty("moderator")]
            public string Moderator = "#55AAFF";

            [JsonProperty("player")]
            public string Player = "#AAFF55";

            [JsonProperty("text")]
            public string Text = "#EEEEEE";

            [JsonProperty("server-label")]
            public string ServerLabel = "#FFD700";

            [JsonProperty("server-text")]
            public string ServerText = "#FFD700";

            [JsonProperty("admin-emoji")]
            public string AdminEmoji = "";

            [JsonProperty("moderator-emoji")]
            public string ModeratorEmoji = "";

            [JsonProperty("player-emoji")]
            public string PlayerEmoji = "";

            [JsonProperty("server-emoji")]
            public string ServerEmoji = "";

            [JsonProperty("server-onjoin")]
            public string ServerOnJoin = "";

            [JsonProperty("server-onjoin-delay")]
            public int ServerOnJoinDelay = DefaultOnJoinDelay;

            [JsonProperty("server-onjoin-repeat")]
            public int ServerOnJoinRepeat = 0;

            [JsonProperty("personal-emoji")]
            public Dictionary<ulong, PersonalEmojiSetting> PersonalEmoji = new Dictionary<ulong, PersonalEmojiSetting>();

            public Settings Copy()
            {
                Settings copy = (Settings)MemberwiseClone();
                copy.PersonalEmoji = new Dictionary<ulong, PersonalEmojiSetting>(PersonalEmoji);
                return copy;
            }
        }

        protected override void LoadDefaultConfig()
        {
            settings = new Settings();
        }

        protected override void LoadConfig()
        {
            try
            {
                base.LoadConfig();
                JObject stored = Config.ReadObject<JObject>();
                if (stored == null)
                    throw new ArgumentException("Configuration is empty");

                JObject schema = JObject.FromObject(new Settings());
                foreach (JProperty property in stored.Properties())
                {
                    JToken expected = schema[property.Name];
                    if (expected == null || property.Value.Type != expected.Type)
                        throw new ArgumentException("Invalid configuration parameter: " + property.Name);
                }

                Settings candidate = stored.ToObject<Settings>();
                Validate(candidate);
                if (!JToken.DeepEquals(stored, JObject.FromObject(candidate)))
                    Config.WriteObject(candidate, true);
                settings = candidate;
            }
            catch (Exception exception)
            {
                settings = null;
                PrintError("Unable to load configuration: " + exception.Message.TrimEnd('.'));
            }
        }

        protected override void SaveConfig()
        {
            if (settings != null)
                Config.WriteObject(settings, true);
        }

        private void Init()
        {
            if (settings == null)
            {
                PrintError("Correct CarboRustxt.json and reload CarboRustxt");
                return;
            }

            try
            {
                DirectoryInfo configDirectory = new DirectoryInfo(Path.GetFullPath(Defines.GetConfigsFolder()));
                logDirectory = Path.Combine(configDirectory.Parent.FullName, LogDirectoryName);
                Directory.CreateDirectory(logDirectory);

                // Format the native outgoing chat packet, not the chat submission.
                harmony = new Harmony(PatchId);
                var original = AccessTools.Method(typeof(ConsoleNetwork), nameof(ConsoleNetwork.BroadcastToAllClients),
                    new[] { typeof(string), typeof(object[]) });
                var prefix = AccessTools.Method(typeof(CarboRustxt), nameof(FormatBroadcast));
                if (original == null || prefix == null)
                    throw new InvalidOperationException("Native chat broadcast method not found");

                instance = this;
                harmony.Patch(original, prefix: new HarmonyMethod(prefix));
                RefreshOnJoinRepeat();
                Puts("Rust Carbon Global Chat Text initialised");
            }
            catch (Exception exception)
            {
                instance = null;
                if (harmony != null)
                    harmony.UnpatchAll(PatchId);
                PrintError("Unable to initialise CarboRustxt: " + exception.Message.TrimEnd('.'));
            }
        }

        private void Unload()
        {
            if (instance == this)
                instance = null;
            if (harmony != null)
                harmony.UnpatchAll(PatchId);
            if (onJoinRepeatTimer != null)
            {
                onJoinRepeatTimer.Destroy();
                onJoinRepeatTimer = null;
            }
        }

        private static string Colour(string value)
        {
            if (value != null && PartialHexPattern.IsMatch(value))
                throw new ArgumentException(PartialHex);
            if (value == null || !HexPattern.IsMatch(value))
                throw new ArgumentException(InvalidHex);
            return value.ToUpperInvariant();
        }

        private static bool IsSteamId(ulong id)
        {
            // Public individual SteamID64, including the entire account ID range.
            return id >= 76561197960265728UL && id <= 76561202255233023UL;
        }

        private static bool TrySteamId(string value, out ulong id)
        {
            return ulong.TryParse(value, NumberStyles.None, Invariant, out id) && IsSteamId(id);
        }

        private static void ValidateEmojiSyntax(string value)
        {
            if (value == null || (value.Length != 0 && !EmojiPattern.IsMatch(value)))
                throw new ArgumentException("ERROR - use :name_of_emoji: without a file extension");
        }

        private static void Validate(Settings value)
        {
            if (value == null)
                throw new ArgumentException("Configuration is empty");
            if (value.Master != 0 && value.Master != 1)
                throw new ArgumentException("ERROR - master must be 0 [disabled] or 1 [enabled]");

            value.Admin = Colour(value.Admin);
            value.Moderator = Colour(value.Moderator);
            value.Player = Colour(value.Player);
            value.Text = Colour(value.Text);
            value.ServerLabel = Colour(value.ServerLabel);
            value.ServerText = Colour(value.ServerText);
            ValidateEmojiSyntax(value.AdminEmoji);
            ValidateEmojiSyntax(value.ModeratorEmoji);
            ValidateEmojiSyntax(value.PlayerEmoji);
            ValidateEmojiSyntax(value.ServerEmoji);

            if (value.ServerOnJoin == null ||
                (value.ServerOnJoin.Length != 0 && string.IsNullOrWhiteSpace(value.ServerOnJoin)) ||
                value.ServerOnJoinDelay < 0 ||
                value.ServerOnJoinRepeat < 0 ||
                (value.ServerOnJoin.Length == 0 && value.ServerOnJoinRepeat != 0))
                throw new ArgumentException("ERROR - invalid server onjoin configuration");

            if (value.PersonalEmoji == null)
                throw new ArgumentException("Invalid personal-emoji configuration");

            foreach (var entry in value.PersonalEmoji)
            {
                if (!IsSteamId(entry.Key) || entry.Value == null || entry.Value.Name == null ||
                    string.IsNullOrEmpty(entry.Value.Emoji))
                    throw new ArgumentException("Invalid personal-emoji entry");
                ValidateEmojiSyntax(entry.Value.Emoji);
            }
        }

        private static string ReadEmoji(string value)
        {
            if (string.IsNullOrEmpty(value) || value.Equals("none", StringComparison.OrdinalIgnoreCase))
                return "";

            ValidateEmojiSyntax(value);

            // Rust resolves custom emoji by the exact filename without its extension.
            string name = EmojiPattern.Match(value).Groups[1].Value;
            string directory = ConVar.Server.GetServerFolder("serveremoji");
            if (!File.Exists(Path.Combine(directory, name + ".png")) &&
                !File.Exists(Path.Combine(directory, name + ".jpg")))
                throw new ArgumentException(MissingEmoji);

            return value;
        }

        private static string RichColour(string colour, string text)
        {
            return "<color=" + colour + ">" + text + "</color>";
        }

        private static string WithEmoji(string emoji, string text)
        {
            return string.IsNullOrEmpty(emoji) ? text : emoji + " " + text;
        }

        private bool OnJoinEnabled(Settings value)
        {
            return instance == this && value != null && value.Master == 1 &&
                !string.IsNullOrEmpty(value.ServerOnJoin);
        }

        private void OnPlayerConnected(BasePlayer player)
        {
            if (!OnJoinEnabled(settings) || player == null || player.net == null ||
                player.net.connection == null)
                return;

            // Capture the connection so a rapid disconnect/reconnect cannot deliver an old welcome.
            var connection = player.net.connection;
            int generation = onJoinGeneration;
            int delay = settings.ServerOnJoinDelay;
            Action deliver = () =>
            {
                Settings value = settings;
                if (generation != onJoinGeneration || !OnJoinEnabled(value) ||
                    player == null || !player.IsConnected || player.net == null ||
                    player.net.connection != connection)
                    return;

                // ChatMessage delivers a server-channel message to this player only.
                player.ChatMessage(RichColour(value.ServerLabel, "SERVER") + " " +
                    WithEmoji(value.ServerEmoji, RichColour(value.ServerText, value.ServerOnJoin)));
            };

            if (delay == 0)
                deliver();
            else
                timer.Once(delay, () => deliver());
        }

        private void RepeatOnJoinMessage()
        {
            Settings value = settings;
            if (!OnJoinEnabled(value) || value.ServerOnJoinRepeat == 0)
                return;

            // Use the existing native server-announcement formatter once, preserving the server icon.
            ConsoleNetwork.BroadcastToAllClients("chat.add", new object[]
            {
                2, 0UL, RichColour("#eee", "SERVER") + " " + value.ServerOnJoin
            });
        }

        private bool RefreshOnJoinRepeat()
        {
            try
            {
                if (onJoinRepeatTimer != null)
                {
                    onJoinRepeatTimer.Destroy();
                    onJoinRepeatTimer = null;
                }

                Settings value = settings;
                if (OnJoinEnabled(value) && value.ServerOnJoinRepeat > 0)
                    onJoinRepeatTimer = timer.Every(value.ServerOnJoinRepeat * 60f, RepeatOnJoinMessage);

                return true;
            }
            catch (Exception exception)
            {
                PrintError("Unable to update onjoin repeat timer: " + exception.Message.TrimEnd('.'));
                return false;
            }
        }

        // Harmony binds the first two arguments by position, independently of their names.
        private static void FormatBroadcast(string __0, ref object[] __1)
        {
            CarboRustxt plugin = instance;
            Settings value = plugin == null ? null : plugin.settings;
            if (value == null || value.Master == 0 || __1 == null)
                return;

            try
            {
                object[] args = __1;

                // Native global player chat: preserve the identity, avatar and other fields.
                if (__0 == "chat.add2" && args.Length == 8 &&
                    args[0] is int channel && channel == 0 &&
                    args[1] is ulong userId && args[2] is string message &&
                    args[3] is string && args[4] is string)
                {
                    BasePlayer player = BasePlayer.FindByID(userId);
                    if (player == null || player.net == null || player.net.connection == null)
                        return;

                    string colour;
                    string emoji;
                    switch (player.net.connection.authLevel)
                    {
                        case 2: colour = value.Admin; emoji = value.AdminEmoji; break;
                        case 1: colour = value.Moderator; emoji = value.ModeratorEmoji; break;
                        default: colour = value.Player; emoji = value.PlayerEmoji; break;
                    }

                    if (value.PersonalEmoji.TryGetValue(userId, out PersonalEmojiSetting personal))
                        emoji = personal.Emoji;

                    object[] formatted = (object[])args.Clone();
                    formatted[2] = WithEmoji(emoji, RichColour(value.Text, message));
                    // Keep Facepunch's own developer name colour.
                    if (!player.IsDeveloper)
                        formatted[4] = colour;
                    __1 = formatted;
                    return;
                }

                // Native server announcements: preserve the Rust server icon.
                if (__0 == "chat.add" && args.Length == 3 &&
                    args[0] is int serverChannel && serverChannel == 2 &&
                    args[1] is ulong serverId && serverId == 0UL &&
                    args[2] is string original)
                {
                    Match match = ServerMessagePattern.Match(original);
                    if (!match.Success)
                        return;

                    object[] formatted = (object[])args.Clone();
                    formatted[2] = RichColour(value.ServerLabel, match.Groups[1].Value) + " " +
                        WithEmoji(value.ServerEmoji, RichColour(value.ServerText, match.Groups[2].Value));
                    __1 = formatted;
                }
            }
            catch (Exception exception)
            {
                // If formatting fails, the original chat packet is still sent.
                if (plugin != null)
                    plugin.PrintError("Unable to format chat: " + exception.Message.TrimEnd('.'));
            }
        }

        private static string Target(string input)
        {
            switch (input.ToLowerInvariant())
            {
                case "owner": return "admin";
                case "mod": return "moderator";
                case "user": return "player";
                case "chat": return "text";
                default: return input.ToLowerInvariant();
            }
        }

        private static bool IsRole(string target)
        {
            return target == "admin" || target == "moderator" || target == "player" || target == "server";
        }

        private static void SetColour(Settings value, string target, string input)
        {
            string colour = Colour(input);
            switch (target)
            {
                case "admin": value.Admin = colour; break;
                case "moderator": value.Moderator = colour; break;
                case "player": value.Player = colour; break;
                case "text": value.Text = colour; break;
                case "server": value.ServerLabel = value.ServerText = colour; break;
                case "server-label": value.ServerLabel = colour; break;
                case "server-text": value.ServerText = colour; break;
                default: throw new ArgumentException("ERROR - unknown colour setting");
            }
        }

        private static void SetEmoji(Settings value, string target, string input)
        {
            string emoji = ReadEmoji(input);
            switch (target)
            {
                case "admin": value.AdminEmoji = emoji; break;
                case "moderator": value.ModeratorEmoji = emoji; break;
                case "player": value.PlayerEmoji = emoji; break;
                case "server": value.ServerEmoji = emoji; break;
                default: throw new ArgumentException("ERROR - unknown emoji setting");
            }
        }

        private static BasePlayer FindPlayer(string name)
        {
            BasePlayer match = null;
            foreach (BasePlayer player in BasePlayer.activePlayerList)
            {
                if (!string.Equals(player.displayName, name, StringComparison.OrdinalIgnoreCase))
                    continue;
                if (match != null && (ulong)match.userID != (ulong)player.userID)
                    throw new ArgumentException("ERROR - multiple players have this name. Use their SteamID64");
                match = player;
            }
            return match;
        }

        private static void SetPersonalEmoji(Settings value, string[] args)
        {
            ulong id;
            string name;
            int emojiIndex;
            if (TrySteamId(args[0], out id))
            {
                BasePlayer player = BasePlayer.FindByID(id);
                name = player != null ? player.displayName : "";
                emojiIndex = 1;

                if (args.Length >= 3 && !args[1].Equals("emoji", StringComparison.OrdinalIgnoreCase))
                {
                    name = args[1];
                    emojiIndex = 2;
                }
                else if (value.PersonalEmoji.TryGetValue(id, out PersonalEmojiSetting previous) && player == null)
                    name = previous.Name;
            }
            else
            {
                BasePlayer player = FindPlayer(args[0]);
                if (player == null)
                    throw new ArgumentException("ERROR - player not found. Use an exact online player name or SteamID64");
                id = (ulong)player.userID;
                name = player.displayName;
                emojiIndex = 1;
            }

            if (args.Length <= emojiIndex ||
                !args[emojiIndex].Equals("emoji", StringComparison.OrdinalIgnoreCase) ||
                args.Length > emojiIndex + 2)
                throw new ArgumentException("ERROR - use carborustxt <SteamID64|player name> [name] emoji [:name:]");

            string emoji = ReadEmoji(args.Length == emojiIndex + 2 ? args[emojiIndex + 1] : "");
            if (emoji.Length == 0)
                value.PersonalEmoji.Remove(id);
            else
                value.PersonalEmoji[id] = new PersonalEmojiSetting { Name = name, Emoji = emoji };
        }

        private static void SetOnJoin(Settings value, string[] args)
        {
            if (args.Length >= 3 && args[2].Equals("delay", StringComparison.OrdinalIgnoreCase))
            {
                if (args.Length != 4 ||
                    !int.TryParse(args[3], NumberStyles.None, Invariant, out int seconds) || seconds < 0)
                    throw new ArgumentException("ERROR - onjoin delay must be a whole number of seconds (0 or greater)");
                value.ServerOnJoinDelay = seconds;
                return;
            }

            if ((args.Length != 3 && args.Length != 5) ||
                string.IsNullOrWhiteSpace(args[2]))
                throw new ArgumentException(OnJoinUsage);

            bool reset = args[2].Equals("reset", StringComparison.OrdinalIgnoreCase);
            if (reset || args[2].Equals("none", StringComparison.OrdinalIgnoreCase))
            {
                if (args.Length != 3)
                    throw new ArgumentException(OnJoinUsage);
                value.ServerOnJoin = "";
                value.ServerOnJoinRepeat = 0;
                if (reset)
                    value.ServerOnJoinDelay = DefaultOnJoinDelay;
                return;
            }

            int minutes = 0;
            if (args.Length == 5 &&
                (!args[3].Equals("repeat", StringComparison.OrdinalIgnoreCase) ||
                !int.TryParse(args[4], NumberStyles.None, Invariant, out minutes) || minutes <= 0))
                throw new ArgumentException("ERROR - repeat must be a positive whole number of minutes");

            value.ServerOnJoin = args[2];
            value.ServerOnJoinRepeat = minutes;
        }

        private static void ApplySetting(Settings value, string[] args)
        {
            string target = Target(args[0]);
            if (target == "master")
            {
                if (args.Length != 2 || (args[1] != "0" && args[1] != "1"))
                    throw new ArgumentException("ERROR - master must be 0 [disabled] or 1 [enabled]");
                value.Master = args[1] == "1" ? 1 : 0;
                return;
            }

            if (target == "server" && args.Length >= 2 &&
                args[1].Equals("onjoin", StringComparison.OrdinalIgnoreCase))
            {
                SetOnJoin(value, args);
                return;
            }

            // Reserve built-in targets; a player with the same name can use SteamID64.
            if (IsRole(target) || target == "text")
            {
                if (IsRole(target) && args.Length >= 2 &&
                    args[1].Equals("emoji", StringComparison.OrdinalIgnoreCase))
                {
                    if (args.Length > 3)
                        throw new ArgumentException("ERROR - use carborustxt " + target + " emoji [:name:]");
                    SetEmoji(value, target, args.Length == 3 ? args[2] : "");
                    return;
                }

                if (target == "server" && args.Length == 3)
                {
                    string part = args[1].ToLowerInvariant();
                    if (part == "label" || part == "text")
                    {
                        SetColour(value, "server-" + part, args[2]);
                        return;
                    }
                }

                if (args.Length != 2)
                    throw new ArgumentException("ERROR - use carborustxt " + target + " #RRGGBB");
                SetColour(value, target, args[1]);
                return;
            }

            SetPersonalEmoji(value, args);
        }

        private static string EscapeLog(string value)
        {
            return (value ?? "").Replace("\\", "\\\\").Replace("\r", "\\r").Replace("\n", "\\n").Replace("\t", "\\t");
        }

        private static string QuoteArgument(string value, bool force = false)
        {
            string escaped = EscapeLog(value).Replace("\"", "\\\"");
            return force || escaped.Length == 0 || Regex.IsMatch(escaped, @"[\s""]")
                ? "\"" + escaped + "\"" : escaped;
        }

        private string AuditLine(ConsoleSystem.Arg arg, string[] args, DateTime timestamp)
        {
            string actor;
            if (arg.Connection != null)
            {
                BasePlayer player = BasePlayer.FindByID(arg.Connection.userid);
                string name = player != null ? player.displayName : arg.Connection.userid.ToString(Invariant);
                actor = EscapeLog(name) + " [authLevel=" + arg.Connection.authLevel + "]";
            }
            else
                actor = arg.IsRcon ? "RCON" : "CONSOLE";

            // Preserve the optional name in the SteamID64 form as a quoted argument.
            var command = new StringBuilder("carborustxt");
            for (int i = 0; i < args.Length; i++)
            {
                bool quotedName = i == 1 && TrySteamId(args[0], out _) &&
                    args.Length >= 3 && args[2].Equals("emoji", StringComparison.OrdinalIgnoreCase);
                bool quotedMessage = i == 2 && args.Length >= 3 &&
                    args[0].Equals("server", StringComparison.OrdinalIgnoreCase) &&
                    args[1].Equals("onjoin", StringComparison.OrdinalIgnoreCase) &&
                    !args[i].Equals("none", StringComparison.OrdinalIgnoreCase) &&
                    !args[i].Equals("delay", StringComparison.OrdinalIgnoreCase) &&
                    !args[i].Equals("reset", StringComparison.OrdinalIgnoreCase);
                command.Append(' ').Append(QuoteArgument(args[i], quotedName || quotedMessage));
            }

            return timestamp.ToString("yyyy-MM-dd HH:mm:ss", Invariant) + " " + actor + " SET: " + command;
        }

        private static string EmojiStatus(string value)
        {
            return string.IsNullOrEmpty(value) ? "none" : value;
        }

        private string Status()
        {
            var lines = new List<string>
            {
                "carborustxt " + Version.ToString(),
                "master = " + settings.Master,
                "admin = " + settings.Admin,
                "moderator = " + settings.Moderator,
                "player = " + settings.Player,
                "text = " + settings.Text,
                "server label = " + settings.ServerLabel,
                "server text = " + settings.ServerText,
                "admin emoji = " + EmojiStatus(settings.AdminEmoji),
                "moderator emoji = " + EmojiStatus(settings.ModeratorEmoji),
                "player emoji = " + EmojiStatus(settings.PlayerEmoji),
                "server emoji = " + EmojiStatus(settings.ServerEmoji),
                "server onjoin = " + (settings.ServerOnJoin.Length == 0 ? "none" :
                    QuoteArgument(settings.ServerOnJoin, true)),
                "server onjoin delay = " + settings.ServerOnJoinDelay.ToString(Invariant) + " seconds",
                "server onjoin repeat = " + (settings.ServerOnJoinRepeat == 0 ? "0 [disabled]" :
                    settings.ServerOnJoinRepeat.ToString(Invariant) + " minutes")
            };
            foreach (var entry in settings.PersonalEmoji)
                lines.Add(entry.Key + " " + QuoteArgument(entry.Value.Name, true) + " emoji = " + entry.Value.Emoji);
            return string.Join("\n", lines);
        }

        [ConsoleCommand("carborustxt"), AuthLevel(2)]
        private void CommandCarboRustxt(ConsoleSystem.Arg arg)
        {
            if (arg.Connection != null && arg.Connection.authLevel != 2)
            {
                arg.ReplyWith("ERROR - owner authorisation required");
                return;
            }

            if (settings == null)
            {
                arg.ReplyWith("Invalid configuration. Correct CarboRustxt.json and reload the plugin");
                return;
            }

            int count = arg.Args == null ? 0 : arg.Args.Length;
            if (count == 0)
            {
                arg.ReplyWith(Status());
                return;
            }

            var args = new string[count];
            for (int i = 0; i < count; i++)
                args[i] = arg.GetString(i) ?? "";

            Settings candidate = settings.Copy();
            try
            {
                ApplySetting(candidate, args);
                Validate(candidate);
            }
            catch (Exception exception)
            {
                arg.ReplyWith(exception.Message.TrimEnd('.'));
                return;
            }

            if (instance != this || logDirectory == null)
            {
                arg.ReplyWith("ERROR - CarboRustxt is not initialised. Check the server console");
                return;
            }

            DateTime now = DateTime.UtcNow;
            string line = AuditLine(arg, args, now);
            try
            {
                Config.WriteObject(candidate, true);
            }
            catch (Exception exception)
            {
                arg.ReplyWith("ERROR - unable to save configuration: " + exception.Message.TrimEnd('.'));
                return;
            }

            Settings previous = settings;
            settings = candidate;

            // Invalidate any pending joins if the master switch or the message is disabled.
            // Re-enabling the feature must not revive previously cancelled welcome messages.
            if (previous.Master == 1 && previous.ServerOnJoin.Length != 0 &&
                (candidate.Master == 0 || candidate.ServerOnJoin.Length == 0))
                onJoinGeneration++;

            // Do not restart the announcement countdown for unrelated configuration changes.
            bool repeatChanged = previous.Master != candidate.Master ||
                previous.ServerOnJoin != candidate.ServerOnJoin ||
                previous.ServerOnJoinRepeat != candidate.ServerOnJoinRepeat;
            bool repeatReady = !repeatChanged || RefreshOnJoinRepeat();

            try
            {
                Directory.CreateDirectory(logDirectory);
                string file = Path.Combine(logDirectory, "carborustxt_config_" +
                    now.ToString("yyyy-MM-dd", Invariant) + ".log");
                File.AppendAllText(file, line + "\n", LogEncoding);
            }
            catch (Exception exception)
            {
                PrintError("Unable to write configuration audit log: " + exception.Message.TrimEnd('.'));
                arg.ReplyWith(repeatReady ? "Saved, but ERROR - configuration change could not be logged" :
                    "Saved, but ERROR - onjoin repeat timer could not be updated and configuration change could not be logged");
                return;
            }

            arg.ReplyWith(repeatReady ? "Saved" :
                "Saved, but ERROR - onjoin repeat timer could not be updated. Check the server console");
        }
    }
}


// 14N4<3:*
