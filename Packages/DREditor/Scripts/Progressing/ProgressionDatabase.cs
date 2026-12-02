//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;
using UnityEngine.Serialization;

namespace DREditor.Progressing
{
    /// <summary>
    /// Database containing the collection of chapters or sections of the game.
    /// </summary>
    [System.Serializable]
    [CreateAssetMenu(menuName = "DREditor/Progression/Database", fileName = "ProgressionDatabase")]
    [MovedFrom(true, "DREditor.Progression")]
    public class ProgressionDatabase : ScriptableObject
    {
        /// <summary>
        /// Special Chapter specifically for the following scenario: <br/>
        /// Moving with a character to another area during a free time event, that area shouldn't have people in it, 
        /// so the game sets the current chapter to this one so that it can be loaded properly. 
        /// </summary>
        [Header("Database containing the collection of chapters or sections of the game.")]
        [Space]
        [Tooltip("Special Chapter specifically for the following scenario: " +
            "\nMoving with a character to another area during a free time event, that area shouldn't have people in it, " +
            "so the game sets the current chapter to this one so that it can be loaded properly. ")]
        [SerializeField] protected Chapter FTEChapter = null;

        /// <summary>
        /// List of chapters that make up the different sections of the game. 
        /// </summary>
        [Tooltip("List of chapters that make up the different sections of the game. ")]
        [FormerlySerializedAs("Chapters")]
        [SerializeField] protected List<Chapter> chapters = new();


        // If Select Type cannot be used for Objectives, add a summary, otherwise, have this class inherit IMutableCollection.
        public virtual List<Chapter> Values => chapters;

        /// <summary>
        /// The count of <see cref="Values"/>.
        /// </summary>
        public virtual int Count => chapters.Count;


        /// <summary>
        /// Retrieves an <see cref="Chapter"/> from <see cref="Values"/>.
        /// </summary>
        /// <param name="index">The index of the desired object in <see cref="Values"/>.</param>
        /// <returns>The <see cref="Chapter"/> at the index <paramref name="index"/> in <see cref="Values"/>.</returns>
        public virtual Chapter this[int index] => chapters[index];


        /// <summary>
        /// Gets the objective whose name matches the specified name.
        /// </summary>
        /// <param name="objectiveName">The name of the objective to find.</param>
        /// <returns>The objective matching <paramref name="objectiveName"/>, otherwise null if not found.</returns>
        public virtual Objective GetObjective(string objectiveName)
        {
            foreach(Chapter chapter in chapters)
                if (chapter.GetObjective(objectiveName) is Objective objective)
                    return objective;

            if (FTEChapter != null)
                return FTEChapter.GetObjective(objectiveName);

            return null;
        }

        /// <summary>
        /// Gets the index of the of the objective from the specified chapter, using <paramref name="loadedProgressionIndex"/> 
        /// as a fallback if not found and applicable.
        /// </summary>
        /// <param name="chapterIndex">The index of the chapter containing the <paramref name="objective"/>.</param>
        /// <param name="objective">The objective to get the index for.</param>
        /// <param name="loadedProgressionIndex">Index to use if the index cannot be found.</param>
        /// <returns>The index of the objective, otherwise -1.</returns>
        public virtual int GetObjectiveIndex(int chapterIndex, Objective objective, int loadedProgressionIndex = -1)
        {
            Chapter chapter = chapters[chapterIndex];

            for (int i = 0; i < chapter.Objectives.Count; i++)
                if (chapter.Objectives[i].Description == objective.Description)
                    return i;

            if (loadedProgressionIndex >= 0)
                return loadedProgressionIndex;

            return -1;
        }
    }
}
