//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using System.Collections.Generic;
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
    /// Abstract class for an End event that does something based on which progression flags are true or false.
    /// </summary>
    [System.Serializable]
    public abstract class VariableBase : EndEventBase
    {
        /// <summary>
        /// The index of the chapter the desired flags are contained on.
        /// </summary>
        [FormerlySerializedAs("Chapter")]
        [SerializeField] protected int chapter = 0;

        /// <summary>
        /// The index of the objective the desired flags are contained on.
        /// </summary>
        [FormerlySerializedAs("Objective")]
        [SerializeField] protected int objective;

        /// <summary>
        /// The indexes of the desired flags to be checked that must be true.
        /// </summary>
        [FormerlySerializedAs("Flags")]
        [SerializeField] protected List<int> flags = new();

        /// <summary>
        /// The indexes of the desired flags to be checked that must be false.
        /// </summary>
        [FormerlySerializedAs("FalseFlags")]
        [SerializeField] protected List<int> falseFlags = new();


        /// <summary>
        /// The index of the chapter the desired flags are contained on.
        /// </summary>
        public virtual int Chapter { get => chapter; set => chapter = value; }

        /// <summary>
        /// The index of the objective the desired flags are contained on.
        /// </summary>
        public virtual int Objective { get => objective; set => objective = value; }

        /// <summary>
        /// The indexes of the desired flags to be checked that must be true.
        /// </summary>
        public virtual List<int> Flags { get => flags; set => flags = value; }

        /// <summary>
        /// The indexes of the desired flags to be checked that must be false.
        /// </summary>
        public virtual List<int> FalseFlags { get => falseFlags; set => falseFlags = value; }
    }
}
