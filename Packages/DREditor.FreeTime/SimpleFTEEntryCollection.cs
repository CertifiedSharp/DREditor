//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using DREditor.Characters;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DREditor.FreeTime
{
    /// <summary>
    ///
    /// </summary>
    [Serializable]
    public class SimpleFTEEntryCollection : ICharacterData
    {
        /// <summary>
        ///
        /// </summary>
        [Header("")]
        [Tooltip("")]
        [TextArea]
        [SerializeField] protected List<string> entries = new();


        /// <summary>
        /// Retrieves the entry at the specified index.
        /// </summary>
        /// <param name="i">The int index of the entry.</param>
        /// <returns>The string entry at the specified index.</returns>
        public string this[int i] => entries[i];


        /// <summary>
        /// The total amount of entries in the collection.
        /// </summary>
        public virtual int Count => entries.Count;

        /// <inheritdoc/>
        public virtual bool IsValid => Count != 0;
    }
}