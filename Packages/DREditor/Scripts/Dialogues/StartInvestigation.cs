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
    /// End event for changing the games active phase.
    /// </summary>
    [System.Serializable]
    public class StartInvestigation : EndEventBase
    {
        /// <summary>
        /// The designated ID for the phase to move to.
        /// </summary>
        [FormerlySerializedAs("ID")]
        [SerializeField] protected int id;

        /// <summary>
        /// Whether to force move to the next objective when the phase changes, ideal if you want the room state to change when the phase does.
        /// </summary>
        [FormerlySerializedAs("NextObjective")]
        [SerializeField] protected bool nextObjective = true;

        /// <summary>
        /// The dialogue to immediately start after the phase change process has completed.
        /// </summary>
        [FormerlySerializedAs("NewDialogue")]
        [SerializeField] protected DialogueCore newDialogue;


        /// <summary>
        /// The designated ID for the phase to move to.
        /// </summary>
        public virtual int ID { get => id; set => id = value; }

        /// <summary>
        /// Whether to force move to the next objective when the phase changes, ideal if you want the room state to change when the phase does.
        /// </summary>
        public virtual bool NextObjective { get => nextObjective; set => nextObjective = value; }

        /// <summary>
        /// The dialogue to immediately start after the phase change process has completed.
        /// </summary>
        public virtual DialogueCore NewDialogue { get => newDialogue; set => newDialogue = value; }
    }
}
