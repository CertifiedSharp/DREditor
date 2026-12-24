//Original Author: SeleniumSoul
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using DREditor.Characters;
using UnityEngine;

namespace DREditor.Dialogues
{
    // Trial Sequence skippable should be an end event?
    /// <summary>
    /// 
    /// </summary>
    [System.Serializable]
    [CreateAssetMenu(menuName = "DREditor/Dialogues/Trial Dialogue", fileName = "New Trial Dialogue")]
    public class TrialDialogue : DialogueBased<TrialLine>, ITrialSequenceSkippable
    {
        /// <summary>
        /// 
        /// </summary>
        [SerializeField] protected int skip = 0;


        /// <inheritdoc/>
        public int Skip { get => skip; set => skip = value; }
    }

    /// <summary>
    /// 
    /// </summary>
    public interface ITrialSequenceSkippable
    {
        /// <summary>
        /// 
        /// </summary>
        int Skip { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    [System.Serializable]
    public class TrialLine : Line, ITrialLine
    {
        /// <summary>
        /// 
        /// </summary>
        [SerializeField] protected bool edit;

        /// <summary>
        /// The index of the target camera animation to be displayed.
        /// </summary>
        [SerializeField] protected int camAnimIdx;

        /// <summary>
        /// The trial camera override data held by this line.
        /// </summary>
        [SelectType]
        [SerializeReference] protected ITCOData tcoData = null;


        /// <summary>
        /// 
        /// </summary>
        public virtual bool Edit { get => edit; set => edit = value; }

        /// <inheritdoc/>
        public virtual int CamAnimIdx { get => camAnimIdx; set => camAnimIdx = value; }

        /// <inheritdoc/>
        public virtual ITCOData TCOData { get => tcoData; set => tcoData = value; }


        public TrialLine() { }

        public TrialLine(Character Speaker, int SpeakerNumber) : base(Speaker, SpeakerNumber) { }

        public TrialLine(Character Speaker, int SpeakerNumber, Expression Expression, int ExpressionNumber) :
            base(Speaker, SpeakerNumber, Expression, ExpressionNumber)
        { }
    }
}