//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DREditor.Dialogues
{
    /// <summary>
    /// The very base form of a dialogue asset.
    /// </summary>
    public abstract class DialogueCore : ScriptableObject, IConvertableDialogue
    {
        /// <inheritdoc/>
        public abstract int LineCount { get; }


        /// <summary>
        /// Static event sending a line to a dialogue manager to preview dialogue gameplay.
        /// </summary>
        public static event Action<DialogueCore, Line> OnDebugLine;


        /// <summary>
        /// Invokes a static event sending a line to a dialogue manager to preview dialogue gameplay.
        /// </summary>
        /// <param name="dialogue">The dialogue asset the line is contained on.</param>
        /// <param name="line">The line to send to a reader to play.</param>
        public static void InvokeDebugLine(DialogueCore dialogue, Line line) => OnDebugLine?.Invoke(dialogue, line);


        /// <inheritdoc/>
        public abstract Line GetLine(int index);

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public abstract List<T> GetLines<T>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dia"></param>
        /// <param name="history"></param>
        /// <returns></returns>
        public abstract bool IsNested(DialogueCore dia, List<DialogueCore> history);

        /// <summary>
        /// Unsummarized since this is temporary code.
        /// </summary>
        public abstract void ConvertEndEvents();
    }
}
