//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using DREditor.Dialogues;
using DREditor.Saving;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DREditor.Backlogging
{
    /// <summary>
    ///
    /// </summary>
	[ClassHeader("")]
    public class BacklogHandler : BacklogHandlerBase, IDRESaveable, IDRELoadable
    {
        /// <summary>
        ///
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected Backlog backlog = null;

        /// <summary>
        ///
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected string dataSaveKey = "BackData";


        /// <inheritdoc/>
        public override object[] GetBacklogLines() => backlog.Lines.ToArray();

        /// <inheritdoc/>
        public override void ClearLines() => backlog.Lines.Clear();

        /// <inheritdoc/>
        public override void AddLine(object o = null) => backlog.AddLine(o);

        /// <inheritdoc/>
        public virtual void Save(Dictionary<string, object> saveData) => 
            saveData.Set(dataSaveKey, new BacklogData(backlog.Lines.ToArray()));

        /// <inheritdoc/>
        public virtual void Load(Dictionary<string, object> saveDatas)
        {
            try
            {
                BacklogData data = saveDatas.Get<BacklogData>(dataSaveKey);

                backlog.Lines.Clear();

                foreach (var line in data.Lines)
                    backlog.Lines.Enqueue(line);
            }
            catch (Exception exception)
            {
                UnityEngine.Debug.LogWarning("ALERT!: The Game could not load Backlog data due to: " + exception.ToString());
            }
        }
    }
}