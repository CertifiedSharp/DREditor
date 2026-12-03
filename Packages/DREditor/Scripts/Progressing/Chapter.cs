//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;
using UnityEngine.Serialization;

namespace DREditor.Progressing
{
    /// <summary>
    ///
    /// </summary>
    [System.Serializable]
    [CreateAssetMenu(menuName = "DREditor/Progression/Chapter", fileName = "Chapter")]
    [MovedFrom(true, "DREditor.Progression")]
    public class Chapter : ScriptableObject
    {
        public string saveTitle;

        public string title;

        
        public List<Objective> Objectives = new();

        public virtual string[] GetObjectives()
        {
            List<string> vs = new();

            foreach (Objective o in Objectives)
                vs.Add(o.Title);

            return vs.ToArray();
        }


        public virtual int IndexOf(string objectiveTitle) => Objectives.IndexOf(GetObjective(objectiveTitle));

        public virtual Objective GetObjective(string objectiveTitle)
        {
            foreach(Objective objective in Objectives)
                if (objective.Title == objectiveTitle)
                    return objective;

            return null;
        }

        public virtual bool HasObjective(IObjective sent)
        {
            foreach (Objective objective in Objectives)
                if (objective.Title == sent.Title)
                    return true;

            return false;
        }
    }

    [System.Serializable]
    [MovedFrom(true, "DREditor.Progression")]
    public class Objective : IObjective
    {
        [Tooltip("")]
        [SerializeField] protected string Description = "";

        [Tooltip("")]
        public ScriptableObject ProgressionGate = null;

        [Tooltip("")]
        public bool KeepInstanceData = false;

        [Tooltip("")]
        public List<ProgressionFlag> Flags = new();


        public virtual string Title => Description;


        public virtual void SetProgressionGate(ScriptableObject ProgressionGate) => this.ProgressionGate = ProgressionGate;

        public virtual int GetRequiredFlagCount() => GetRequiredFlagList().Count;

        public virtual List<ProgressionFlag> GetRequiredFlagList()
        {
            List<ProgressionFlag> tmpFlags = new();

            foreach (ProgressionFlag flag in Flags)
                if (!flag.optional)
                    tmpFlags.Add(flag);

            return tmpFlags;
        }

        public virtual string[] GetFlagNames()
        {
            string[] tmp = new string[Flags.Count];

            for (int i = 0; i < Flags.Count; i++)
                tmp[i] = Flags[i].name;

            return tmp;
        }

        public virtual string GetOverrideFlag()
        {
            foreach (ProgressionFlag flag in Flags)
                if (!string.IsNullOrEmpty(flag.toObjective))
                    return flag.toObjective;

            return "";
        }

        public virtual object Clone()
        {
            Objective objective = new()
            {
                Description = Title,
                ProgressionGate = ProgressionGate,
                KeepInstanceData = KeepInstanceData
            };

            for (int i = 0; i < Flags.Count; i++)
                objective.Flags.Add((ProgressionFlag)Flags[i].Clone());

            return objective;
        }
    }

    public interface IObjective
    {
        string Title { get; }
    }

    [System.Serializable]
    [MovedFrom(true, "DREditor.Progression")]
    public class ProgressionFlag
    {
        public string name;
        public bool triggered;
        public bool optional = false;
        public string toObjective;

        public virtual void SetTriggered(bool triggered) => this.triggered = triggered;

        public ProgressionFlag() { }

        public ProgressionFlag(bool triggered) => this.triggered = triggered;

        public virtual object Clone()
        {
            ProgressionFlag newFlag = new(triggered)
            {
                name = name,
                optional = optional,
                toObjective = toObjective
            };

            return newFlag;
        }
    }
}