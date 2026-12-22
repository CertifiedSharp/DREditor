//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using DREditor.Dialogues.Events;
using System;
using System.Collections;
using System.Linq;

namespace DREditor.Dialogues
{
    /// <summary>
    /// Helpful utility class for handling <see cref="IDialogueEventCollection"/>s.
    /// </summary>
    public static class DialogueEventUtility
    {
        /// <summary>
        /// Invokes a callback function if there are any <typeparamref name="T"/> events in the collection.
        /// </summary>
        /// <typeparam name="T">The type of dialogue event being searched for.</typeparam>
        /// <param name="currentLine">The current collection being scanned.</param>
        /// <param name="onEventFound">Callback function to invoke if there are any <typeparamref name="T"/> events in the collection.</param>
        public static void ContainsDialogueEvent<T>(IDialogueEventCollection currentLine, Action<T> onEventFound)
            where T : IDialogueEvent
        {
            if (currentLine.DialogueEvents.FirstOrDefault(n => n is T) is T dialogueEvent)
                onEventFound?.Invoke(dialogueEvent);
        }

        /// <summary>
        /// Invokes and waits for a coroutine to finish if a <typeparamref name="T"/> event is found in the collection.
        /// </summary>
        /// <typeparam name="T">The type of dialogue event being searched for.</typeparam>
        /// <param name="currentLine">The current collection being scanned.</param>
        /// <param name="onEventFound">The coroutine to invoke when a <typeparamref name="T"/> is found.</param>
        public static IEnumerator TriggerDialogueEventRoutine<T>(IDialogueEventCollection currentLine, Func<T, IEnumerator> onEventFound)
            where T : IDialogueEvent
        {
            if (currentLine.DialogueEvents.FirstOrDefault(n => n is T) is T dialogueEvent)
                yield return onEventFound(dialogueEvent);

            yield break;
        }
    }
}