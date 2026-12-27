//Backlog Scriptable Object script for DREditor Author: SeleniumSoul
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
#if NEWTONSOFT_JSON
using Newtonsoft.Json;
#endif
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;
using UnityEngine.Serialization;

namespace DREditor.Dialogues
{
    /// <summary>
    /// Default implementation of a back log line that contains audio for the line, the characters alias and the color of the text.
    /// </summary>
    [System.Serializable]
    [MovedFrom(true, sourceClassName: "BacklogLines")]
    public class BacklogLine : BacklogLineBase
    {
        /// <summary>
        /// The alias for the character that spoke during this line.
        /// </summary>
        [FormerlySerializedAs("AliasNum")]
#if NEWTONSOFT_JSON
        [JsonProperty("AliasNum")]
#endif
        [SerializeField] protected int aliasNum = -1;

        /// <summary>
        /// The audio of what a character said during this line.
        /// </summary>
        [FormerlySerializedAs("Voice")]
#if NEWTONSOFT_JSON
        [JsonProperty("Voice")]
#endif
        [SerializeField] protected string voice;

        /// <summary>
        /// The color of the text of what a character said during this line.
        /// </summary>
        [SerializeField] protected Color color = Color.white;


        /// <summary>
        /// The alias for the character that spoke during this line.
        /// </summary>
        public virtual int AliasNum { get => aliasNum; set => aliasNum = value; }

        /// <summary>
        /// The audio of what a character said during this line.
        /// </summary>
        public virtual string Voice { get => voice; set => voice = value; }

        /// <summary>
        /// The color of the text of what a character said during this line.
        /// </summary>
        public virtual Color Color { get => color; set => color = value; }


        public BacklogLine() { }

        public BacklogLine(string charFirstName, string text)
        {
            this.charFirstName = charFirstName;

            this.text = text;
        }

        public BacklogLine(string charFirstName, string text,
            int aliasNum, string voice, Color color) : this(charFirstName, text)
        {
            this.aliasNum = aliasNum;

            this.voice = voice;

            this.color = color;
        }
    }
}