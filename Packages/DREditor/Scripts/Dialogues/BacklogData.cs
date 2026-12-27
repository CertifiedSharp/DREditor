//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
#if NEWTONSOFT_JSON
using Newtonsoft.Json;
#endif
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Dialogues
{
    /// <summary>
    /// The data for the games dialogue history that's saved to a save file.
    /// </summary>
    [System.Serializable]
    public class BacklogData
    {
        /// <summary>
        /// The collection of dialogue lines previously spoken in gameplay.
        /// </summary>
        [FormerlySerializedAs("Lines")]
#if NEWTONSOFT_JSON
        [JsonProperty("Lines", ItemConverterType = typeof(BacklogLineConverter))]
#endif
        [SerializeReference] protected BacklogLineBase[] lines;


        /// <summary>
        /// The collection of dialogue lines previously spoken in gameplay.
        /// </summary>
        public virtual BacklogLineBase[] Lines => lines;


        public BacklogData() { }

        public BacklogData(BacklogLineBase[] lines) => this.lines = lines;
    }
}