//Author: Benjamin "Sweden" Jillson : sweden_gaming For Project Eden's Garden
using System.Collections.Generic;
using UnityEngine;

namespace DREditor.Dialogues
{
    /// <summary>
    /// 
    /// </summary>
    [System.Serializable]
    [CreateAssetMenu(menuName = "DREditor/Dialogues/Multi Trial Dialogue", fileName = "New MultiTrial Dialogue")]
    public class MultiTrialDialogue : DialogueBased<MultiTrialLine>, ITrialSequenceSkippable
    {
        /// <summary>
        /// 
        /// </summary>
        [SerializeField] protected int skip = 0;
#if UNITY_EDITOR
        /// <summary>
        /// 
        /// </summary>
        [SerializeField] protected bool autoAssignPanelNums = true;

        /// <summary>
        /// 
        /// </summary>
        [SerializeField] protected List<int> panelCharacterNumbers = new();

        /// <summary>
        /// 
        /// </summary>
        [SerializeField] protected List<int> assignedPanelNumbers = new();
#endif

        /// <inheritdoc/>
        public int Skip { get => skip; set => skip = value; }
#if UNITY_EDITOR
        /// <summary>
        /// 
        /// </summary>
        public virtual bool AutoAssignPanelNums { get => autoAssignPanelNums; set => autoAssignPanelNums = value; }

        /// <summary>
        /// 
        /// </summary>
        public virtual List<int> PanelCharacterNumbers => panelCharacterNumbers;

        /// <summary>
        /// 
        /// </summary>
        public virtual List<int> AssignedPanelNumbers => assignedPanelNumbers;
#endif
    }

    /// <summary>
    /// 
    /// </summary>
    [System.Serializable]
    public class MultiTrialLine : TrialLine, IMultiPanelHolder
    {
        /// <summary>
        /// 
        /// </summary>
        [SerializeField] protected bool showEditorPanels = false;

        /// <summary>
        /// 
        /// </summary>
        [SerializeField] protected int panelNum = 0;

        /// <summary>
        /// 
        /// </summary>
        [SerializeField] protected List<MultiPanel> multiPanels = new();


        /// <inheritdoc/>
        public virtual bool ShowEditorPanels { get => showEditorPanels; set => showEditorPanels = value; }

        /// <inheritdoc/>
        public virtual int PanelNumber { get => panelNum; set => panelNum = value; }

        /// <inheritdoc/>
        public virtual List<MultiPanel> MultiPanels => multiPanels;


        public MultiTrialLine() { }

        public MultiTrialLine(List<MultiPanel> multiPanels) => this.multiPanels = multiPanels;
    }

    /// <summary>
    /// 
    /// </summary>
    public interface IMultiPanelHolder
    {
        /// <summary>
        ///
        /// </summary>
        bool ShowEditorPanels { get; set; }

        /// <summary>
        ///
        /// </summary>
        int PanelNumber { get; set; }

        /// <summary>
        /// 
        /// </summary>
        List<MultiPanel> MultiPanels { get; }
    }

    /// <summary>
    /// 
    /// </summary>
    [System.Serializable]
    public class MultiPanel : LineBase, ITrialLine
    {
        /// <summary>
        /// 
        /// </summary>
        [SerializeField] protected int panelNum;

        /// <summary>
        /// 
        /// </summary>
        [SerializeField] protected int camAnimIdx;

        /// <summary>
        /// 
        /// </summary>
        [SelectType]
        [SerializeReference] protected ITCOData tcoData = null;

        
        /// <summary>
        /// 
        /// </summary>
        public virtual int PanelNumber { get => panelNum; set => panelNum = value; }

        /// <inheritdoc/>
        public virtual int CamAnimIdx { get => camAnimIdx; set => camAnimIdx = value; }

        /// <inheritdoc/>
        public virtual ITCOData TCOData { get => tcoData; set => tcoData = value; }


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public virtual TrialLine ConvertToLine()
        {
            TrialLine line = new(Speaker, SpeakerNumber, Expression, ExpressionNumber)
            {
                CamAnimIdx = camAnimIdx,

                TCOData = tcoData
            };

            return line;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="line"></param>
        public virtual void Merge(TrialLine line)
        {
            Speaker = line.Speaker;

            SpeakerNumber = line.SpeakerNumber;

            Expression = line.Expression;

            ExpressionNumber = line.ExpressionNumber;

            CamAnimIdx = line.CamAnimIdx;

            TCOData = line.TCOData;
        }
    }
}