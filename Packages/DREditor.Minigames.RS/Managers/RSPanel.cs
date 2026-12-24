//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using DREditor.Dialogues;
using DREditor.Minigames.Debates;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DREditor.Minigames.RS.Managers
{
    /// <summary>
    ///
    /// </summary>
    [Serializable]
    public class RSPanel : Panel, IMultiPanelHolder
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
        public bool ShowEditorPanels { get => showEditorPanels; set => showEditorPanels = value; }

        /// <inheritdoc/>
        public int PanelNumber { get => panelNum; set => panelNum = value; }

        /// <inheritdoc/>
        public List<MultiPanel> MultiPanels => multiPanels;
    }
}