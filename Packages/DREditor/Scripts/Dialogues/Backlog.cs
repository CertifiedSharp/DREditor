//Backlog Scriptable Object script for DREditor Author: SeleniumSoul
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Dialogues
{
    /// <summary>
    /// Scriptable Object that manages the queue of backlog lines during gameplay.
    /// </summary>
    [System.Serializable]
    [CreateAssetMenu(menuName = "DREditor/Dialogues/Backlog File", fileName = "New Backlog File")]
    public class Backlog : ScriptableObject
    {
        /// <summary>
        /// The total amount of lines the backlog can contain.
        /// </summary>
        [Header("Scriptable Object that manages the queue of backlog lines during gameplay.")]
        [Divider]
        [Tooltip("The total amount of lines the backlog can contain.")]
        [FormerlySerializedAs("Capacity")]
        [SerializeField] protected int capacity = 50;


        /// <summary>
        /// The collection queue of dialogue lines previously spoken in gameplay.
        /// </summary>
        [SerializeField] protected Queue<BacklogLineBase> lines = new();


        /// <summary>
        /// The total amount of lines the backlog can contain.
        /// </summary>
        public virtual int Capacity { get => capacity; set => capacity = value; }

        /// <summary>
        /// The collection queue of dialogue lines previously spoken in gameplay.
        /// </summary>
        public virtual Queue<BacklogLineBase> Lines => lines;


        /// <summary>
        /// Adds a line to the backlog queue if it inherits <see cref="BacklogLineBase"/>. Will ignore it otherwise.
        /// </summary>
        /// <param name="potentialLine">The backlog line assumed to be inheriting <see cref="BacklogLineBase"/>.</param>
        public virtual void AddLine(object potentialLine)
        {
            if (potentialLine is not BacklogLineBase line)
                return;

            Lines.Enqueue(line);

            if (Lines.Count >= Capacity)
                Lines.Dequeue();
        }
    }
}