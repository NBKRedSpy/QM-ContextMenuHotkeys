using MGSC;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace QM_ContextMenuHotkeys
{

    /// <summary>
    /// A key mapping to a menu command.
    /// Ex:  D to the Drop
    /// </summary>
    public class CommandBindKey
    {

        [JsonConverter(typeof(StringEnumConverter))]
        public KeyCode  Key { get; set; }

        /// <summary>
        /// An optional description of the key.  Useful for commands that use a number or are mod based.
        /// </summary>
        public string Description { get; set; }

        [JsonConverter(typeof(IgnoreUnknownEnumConverter))]
        public ContextMenuCommand Command  { get; set; }

        public CommandBindKey()
        {
            
        }

        public CommandBindKey(KeyCode key, ContextMenuCommand command, string description = "")
        {
            Key = key;
            Command = command;
            Description = description;
        }
    }
}
