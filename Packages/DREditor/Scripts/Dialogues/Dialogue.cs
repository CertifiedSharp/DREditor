//Author: Happy30
//Edited by: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Dialogues
{
    [System.Serializable]
    [CreateAssetMenu(menuName = "DREditor/Dialogues/Dialogue", fileName = "New Dialogue", order = 1)]
    public class Dialogue : DialogueBased<Line>, IInstantAbleDialogue
    {
        [FormerlySerializedAs("UnlockPause")]
        public bool unlockPause = false;
        public bool UnlockPause { get => unlockPause; set => unlockPause = value; }

        [FormerlySerializedAs("UnlockPauseOption")]
        public bool unlockPauseOption = false;
        public bool UnlockPauseOption { get => unlockPauseOption; set => unlockPauseOption = value; }

        [FormerlySerializedAs("PauseOptionNum")]
        public int pauseOptionNum = 0;
        public int PauseOptionNum { get => pauseOptionNum; set => pauseOptionNum = value; }

        [FormerlySerializedAs("PauseOptionTo")]
        public bool pauseOptionTo = true;
        public bool PauseOptionTo { get => pauseOptionTo; set => pauseOptionTo = value; }

        public List<Choice> Choices = new();
        public StartInvestigation StartInvestigation = new();
        public EndEvent EndEvent = new();

        public void SetEndEvent(EndEvent EndEvent) => this.EndEvent = EndEvent;

        [FormerlySerializedAs("IsInstant")]
        [SerializeField] protected bool isInstant = false;


        public virtual bool IsInstant { get => isInstant; set => isInstant = value; }


        public override bool IsNested(DialogueCore dia, List<DialogueCore> history)
        {
            var choices = GetEndEvent<ChoiceEvent>().Choices;

            foreach (var choice in choices)
            {
                if (choice is Choice Choice && Choice.NextDialogue != null)
                {
                    if (history.Contains(Choice.NextDialogue))
                        return false;

                    if (Choice.NextDialogue == dia)
                        return true;
                    else
                    {
                        history.Add(Choice.NextDialogue);

                        if (Choice.NextDialogue.IsNested(dia, history))
                            return true;
                    }
                }
            }

            return base.IsNested(dia, history);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public virtual bool ContainsCharacterNamed(string name)
        {
            foreach (var line in lines)
                if (line.Speaker != null && line.Speaker.FirstName == name)
                    return true;

            return false;
        }
        

#if UNITY_EDITOR
        protected override void ConvertEndEventInstances()
        {
            AddExistingChoices();

            AddExistingEvent(StartInvestigation);

            AddExistingEvent(EndEvent);

            base.ConvertEndEventInstances();
        }

        protected virtual void AddExistingChoices()
        {
            if (Choices != null && Choices.Count > 0)
            {
                var choiceEvent = new ChoiceEvent();

                foreach (var choice in Choices)
                    if (!string.IsNullOrEmpty(choice.ChoiceText) || choice.nextDialogue != null || choice.callBreak)
                        choiceEvent.Choices.Add(choice);

                EndEvents.Add(choiceEvent);
            }
        }

        protected override void ClearOldEndEvents()
        {
            Choices = null;

            StartInvestigation = null;

            EndEvent = null;

            base.ClearOldEndEvents();
        }
#endif
    }
}