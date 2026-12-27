//Backlog Scriptable Object script for DREditor Author: SeleniumSoul
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
#if NEWTONSOFT_JSON
using Newtonsoft.Json;
#endif
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Dialogues
{
    /// <summary>
    /// Base abstract class for a backlog of dialogue characters have spoken.
    /// </summary>
    [System.Serializable]
    public abstract class BacklogLineBase
    {
        /// <summary>
        /// The text of what a character said during this line.
        /// </summary>
        [FormerlySerializedAs("Text")]
#if NEWTONSOFT_JSON
        [JsonProperty("Text")]
#endif
        [SerializeField] protected string text;

        /// <summary>
        /// The first name of a character that spoke during this line.
        /// </summary>
        [FormerlySerializedAs("CharFirstName")]
#if NEWTONSOFT_JSON
        [JsonProperty("CharFirstName")]
#endif
        [SerializeField] protected string charFirstName;


        /// <summary>
        /// The text of what a character said during this line.
        /// </summary>
        public virtual string Text { get => text; set => text = value; }

        /// <summary>
        /// The first name of the character that spoke during this line.
        /// </summary>
        public virtual string CharFirstName { get => charFirstName; set => charFirstName = value; }
    }
}