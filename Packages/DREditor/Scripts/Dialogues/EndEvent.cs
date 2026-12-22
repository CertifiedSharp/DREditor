//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Dialogues
{
    /* ALERT: The following should be applied to this script after DREditor Ver.0.1.12 :
     * Insead of EndEventBase investigate just using IEndEvent.
     * Investigate moving this script to ???.
     * Remember to apply the MovedFrom Attribute properly if this script is moved.
     * If this is moved, also make sure that the Dialogue Event converter tool converts this stuff properly.
    */
    /// <summary>
    /// End event for calling a string dialogue event and whether the game should break out of the dialogue sequence/system.
    /// </summary>
    [System.Serializable]
    public class EndEvent : EndEventBase
    {
        /// <summary>
        /// The string the dialogue event system should invoke when raising this end event.
        /// </summary>
        [FormerlySerializedAs("CustomCall")]
        [SerializeField] protected string customCall;

        /// <summary>
        /// Whether to break out of the dialogue sequence/system.
        /// </summary>
        [FormerlySerializedAs("CallBreak")]
        [SerializeField] protected bool callBreak = false;


        /// <summary>
        /// The string the dialogue event system should invoke when raising this end event.
        /// </summary>
        public virtual string CustomCall { get => customCall; set => customCall = value; }

        /// <summary>
        /// Whether to break out of the dialogue sequence/system.
        /// </summary>
        public virtual bool CallBreak { get => callBreak; set => callBreak = value; }
    }
}
