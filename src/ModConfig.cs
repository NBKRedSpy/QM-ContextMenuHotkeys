using MGSC;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace QM_ContextMenuHotkeys
{

    public class ModConfig
    {

        public const string LatestConfigVersion = "2.0";

        /// <summary>
        /// The string version of the hotkeys.
        /// Necessary since 0-9 are prefixed with Alpha
        /// </summary>
        public static List<string> KeyStrings { get; private set; }

        /// <summary>
        /// The shortcut keys by context menu command.
        /// </summary>
        public static Dictionary<ContextMenuCommand, string> KeyBindStrings { get; private set; }


        /// <summary>
        /// The configuration version.  Used to assist with conversion
        /// </summary>
        public string ConfigVersion;

        /// <summary>
        /// The Key to command binding. Ex:  E to Equip, D to Drop, etc.
        /// </summary>
        public List<CommandBindKey> CommandBinds { get; set; }

        public ModConfig()
        {
            //Defaults
            CommandBinds = new List<CommandBindKey>()
            {
                new CommandBindKey(KeyCode.X, ContextMenuCommand.Disassemble),
                new CommandBindKey(KeyCode.X, ContextMenuCommand.DisassembleAll),
                new CommandBindKey(KeyCode.O, ContextMenuCommand.DisassembleX1),
                new CommandBindKey(KeyCode.D, ContextMenuCommand.Drop),
                new CommandBindKey(KeyCode.E, ContextMenuCommand.Equip),
                new CommandBindKey(KeyCode.E, ContextMenuCommand.Eat),
                new CommandBindKey(KeyCode.R, ContextMenuCommand.Reload),
                new CommandBindKey(KeyCode.T, ContextMenuCommand.Take),
                new CommandBindKey(KeyCode.Q, ContextMenuCommand.Unequip),
                new CommandBindKey(KeyCode.W, ContextMenuCommand.UnloadAmmo),
                new CommandBindKey(KeyCode.Alpha1, ContextMenuCommand.FixWound),
                new CommandBindKey(KeyCode.Alpha2, ContextMenuCommand.Repair),
                new CommandBindKey(KeyCode.Alpha5, ContextMenuCommand.UnlockDatadisk),
                new CommandBindKey(KeyCode.A, ContextMenuCommand.Augment),
                new CommandBindKey(KeyCode.A, ContextMenuCommand.RemoveAugmentation),
                new CommandBindKey(KeyCode.A, ContextMenuCommand.Implant),
                new CommandBindKey(KeyCode.A, ContextMenuCommand.RemoveImplants),

                //Add the game's commands that are ints instead of in the Enum for some reason.
                new CommandBindKey(KeyCode.V, (ContextMenuCommand)99_999,"Split Stacks"),
                new CommandBindKey(KeyCode.V, (ContextMenuCommand)100_000, "Split Stacks Confirm"),

                //Mods
                new CommandBindKey(KeyCode.Alpha3, (ContextMenuCommand)610_000, 
                    "Lock Items Mod Toggle - https://steamcommunity.com/sharedfiles/filedetails/?id=3444150354"),
                new CommandBindKey(KeyCode.F, (ContextMenuCommand)620_000, 
                    "Storage and Backpack Sort, Drop, and Drop One - Drop One Command https://steamcommunity.com/sharedfiles/filedetails/?id=3461186439"),
                new CommandBindKey(KeyCode.Alpha4, (ContextMenuCommand)101, 
                    "MonkeFavorites Add Favorite - https://steamcommunity.com/sharedfiles/filedetails/?id=3404205113"),
                new CommandBindKey(KeyCode.Alpha4, (ContextMenuCommand)102,
                    "MonkeFavorites Remove Favorite - https://steamcommunity.com/sharedfiles/filedetails/?id=3404205113"),

            };
        }


        public static ModConfig LoadConfig(string configPath)
        {
            ModConfig config;

            try
            {
                if (!File.Exists(configPath))
                {
                    config = new ModConfig();
                    string jsonText = JsonConvert.SerializeObject(config, Plugin.JsonSettings);
                    File.WriteAllText(configPath, jsonText);
                }
                else
                {
                    string jsonText = File.ReadAllText(configPath);
                    config = JsonConvert.DeserializeObject<ModConfig>(jsonText, Plugin.JsonSettings);
                    //Add any commands which may have been added to the enum since the config file was created.

                    config.RemoveInvalidEnums();
                    config.AddMissingCommands();

                    //Re-write the config file if it is different than what was loaded from disk.
                    config.RewriteConfigFileIfDifferent(configPath, jsonText);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Unable to process config {configPath}.  Loading defaults");
                Debug.LogError(ex.ToString());

                config = new ModConfig();
            }

            config.InitKeyStrings();
            return config;  
        }

        /// <summary>
        /// Removes the invalid enums from the JSON parsing.
        /// This will be from enums that were removed.
        /// </summary>
        public void RemoveInvalidEnums()
        {
            CommandBinds.RemoveAll(x => x.Command == (ContextMenuCommand)int.MinValue);
        }

        /// <summary>
        /// Adds any binding commands that do not already have an entry in the binding list.
        /// </summary>
        /// <returns></returns>
        public void AddMissingCommands()    
        {
            //Get the defaults in case custom items are added, as well as the defaults for new keys.
            ModConfig defaultConfig = new ModConfig();

            CommandBinds.AddRange(defaultConfig.CommandBinds.Where(x => !CommandBinds.Any(y => y.Command == x.Command)));

            //Add any commands that were added to the game's enum since the config file was created.
            List<CommandBindKey> newCommands =
                Enum.GetValues(typeof(ContextMenuCommand)).Cast<ContextMenuCommand>()
                .Where(x => !CommandBinds.Any(y => y.Command == x))     
                .Select(x => new CommandBindKey(KeyCode.None, x))
                .ToList();

            CommandBinds.AddRange(newCommands);
        }

        public void InitKeyStrings()
        {
            KeyBindStrings = CommandBinds.ToDictionary(x => x.Command, x => FormatKeyCode(x.Key));
        }

        public string FormatKeyCode(KeyCode code)
        {
            switch (code)
            {
                case KeyCode.Alpha0:
                    return "0";
                case KeyCode.Alpha1:
                    return "1";
                case KeyCode.Alpha2:
                    return "2";
                case KeyCode.Alpha3:
                    return "3";
                case KeyCode.Alpha4:
                    return "4";
                case KeyCode.Alpha5:
                    return "5";
                case KeyCode.Alpha6:
                    return "6";
                case KeyCode.Alpha7:
                    return "7";
                case KeyCode.Alpha8:
                    return "8";
                case KeyCode.Alpha9:
                    return "9";
                case KeyCode.Keypad0:
                    return "Num0";

                case KeyCode.Keypad1:
                    return "Num1";
                case KeyCode.Keypad2:
                    return "Num2";
                case KeyCode.Keypad3:
                    return "Num3";
                case KeyCode.Keypad4:
                    return "Num4";
                case KeyCode.Keypad5:
                    return "Num5";
                case KeyCode.Keypad6:
                    return "Num6";
                case KeyCode.Keypad7:
                    return "Num7";
                case KeyCode.Keypad8:
                    return "Num8";
                case KeyCode.Keypad9:
                    return "Num9";
                case KeyCode.None:
                    return "";
                default:
                    return code.ToString();
            }
        }

        /// <summary>
        /// Used to re-write the config file to remove any settings that are no longer used
        /// and new defaults.
        /// This is a bit of a heavy handed hack to get the config file to be up to date.
        /// </summary>
        /// <param name="configPath">The path to the config file</param>
        /// <param name="existingText">The text that was loaded from the config file on disk.</param>
        public void RewriteConfigFileIfDifferent(string configPath, string existingJson)
        {
            string newJson = JsonConvert.SerializeObject(this, Plugin.JsonSettings);

            if (existingJson == newJson) return;

            File.WriteAllText(configPath, newJson);
        }

    }
}