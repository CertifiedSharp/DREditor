//Author: Happy30
//Edited by: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using DREditor.EventObjects;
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
    /// End event that moves to dialogue based on which progression flags are true or false.
    /// </summary>
    [System.Serializable]
    public class Variable : VariableBase
    {
        /// <summary>
        /// The global event to use to override the flag evaluation if filled.
        /// </summary>
        [FormerlySerializedAs("BoolVariable")]
        [SerializeField] protected BoolWithEvent boolVariable;
        
        /// <summary>
        /// The dialogue to direct to when the result of the evaluation is true.
        /// </summary>
        public DialogueCore NextDialogueTrue;

        /// <summary>
        /// The index of the line to move to, on the dialogue to direct to when the result of the evaluation is true.
        /// </summary>
        public int NextIndexInDialogueTrue;

        /// <summary>
        /// The dialogue to direct to when the result of the evaluation is false.
        /// </summary>
        public DialogueCore NextDialogueFalse;

        /// <summary>
        /// The index of the line to move to, on the dialogue to direct to when the result of the evaluation is false.
        /// </summary>
        public int NextIndexInDialogueFalse;


        /// <summary>
        /// The global event to use to override the flag evaluation if filled.
        /// </summary>
        public virtual BoolWithEvent BoolVariable { get => boolVariable; set => boolVariable = value; }
    }
}