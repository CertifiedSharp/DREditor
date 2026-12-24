//Author: Happy30
//Edited by: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Dialogues
{
    /// <summary>
    /// 
    /// </summary>
    [System.Serializable]
    [CreateAssetMenu(menuName = "DREditor/Dialogues/Dialogue", fileName = "New Dialogue", order = 1)]
    public class Dialogue : DialogueBased<Line>, IInstantAbleDialogue
    {
        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("UnlockPause")]
        [SerializeField] protected bool unlockPause = false;
        
        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("UnlockPauseOption")]
        [SerializeField] protected bool unlockPauseOption = false;
        
        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("PauseOptionNum")]
        [SerializeField] protected int pauseOptionNum = 0;
       
        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("PauseOptionTo")]
        [SerializeField] protected bool pauseOptionTo = true;

        /// <summary>
        /// Whether the dialogue will displayed instantly. (Instant style dialogue)
        /// </summary>
        [FormerlySerializedAs("IsInstant")]
        [SerializeField] protected bool isInstant = false;

        /// <summary>
        /// Unsummarized since this is temporary code.
        /// </summary>
        public List<Choice> Choices = new();

        /// <summary>
        /// Unsummarized since this is temporary code.
        /// </summary>
        public StartInvestigation StartInvestigation = new();

        /// <summary>
        /// Unsummarized since this is temporary code.
        /// </summary>
        public EndEvent EndEvent = new();


        /// <summary>
        /// 
        /// </summary>
        public virtual bool UnlockPause { get => unlockPause; set => unlockPause = value; }

        /// <summary>
        /// 
        /// </summary>
        public virtual bool UnlockPauseOption { get => unlockPauseOption; set => unlockPauseOption = value; }

        /// <summary>
        /// 
        /// </summary>
        public virtual int PauseOptionNum { get => pauseOptionNum; set => pauseOptionNum = value; }

        /// <summary>
        /// 
        /// </summary>
        public virtual bool PauseOptionTo { get => pauseOptionTo; set => pauseOptionTo = value; }

        /// <inheritdoc/>
        public virtual bool IsInstant { get => isInstant; set => isInstant = value; }


        /// <inheritdoc/>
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
        /// <inheritdoc/>
        protected override void ConvertEndEventInstances()
        {
            AddExistingChoices();

            AddExistingEvent(StartInvestigation);

            AddExistingEvent(EndEvent);

            base.ConvertEndEventInstances();
        }

        /// <summary>
        /// Unsummarized since this is temporary code.
        /// </summary>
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

        /// <inheritdoc/>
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