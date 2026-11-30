//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using System;
using UnityEngine;

namespace DREditor.Gates
{
    /// <summary>
    /// Handles directing the player to a specific scene during a specific point in time.
    /// </summary>
    [Serializable]
    public class VariantGate : GateVariantBase
    {
        /// <summary>
        /// The chapter index that corresponds with the scene name.
        /// </summary>
        [Header("Handles directing the player to a specific scene during a specific point in time.")]
        [Divider]
        [Tooltip("The chapter index that corresponds with the scene name.")]
        [SerializeField] protected int chapter = 0;

        /// <summary>
        /// The name of the objective that corresponds with the scene name.
        /// </summary>
        [Tooltip("The name of the objective that corresponds with the scene name.")]
        [SerializeField] protected string objectiveName;

        /// <summary>
        /// The name of the scene to direct the player to based off this variant's point in time in the game.
        /// </summary>
        [Tooltip("The name of the scene to direct the player to based off this variant's point in time in the game.")]
        [SerializeField] protected string sceneName;


        /// <inheritdoc/>
        public override bool IsGateFor(string scene) => sceneName == scene;


        /// <inheritdoc/>
        public override bool IsVariantDuring(int chapter, string objectiveName, out string sceneName) =>
            (sceneName = GetSceneFor(chapter, objectiveName)) != null;

        /// <summary>
        /// Gets the name of the scene to direct the player to based off of the point in time in the game.
        /// </summary>
        /// <param name="chapter">Index of the chapter that must match a gate variant for that point in time.</param>
        /// <param name="objectiveName">The name of the objective that must match a gate variant for that point in time.</param>
        /// <returns>The name of the scene to direct the player to based off of the point in time in the game.</returns>
        protected virtual string GetSceneFor(int chapter, string objectiveName) => 
            SceneNameValid() && ProgressionMatches(chapter, objectiveName) ? sceneName : null;

        /// <summary>
        /// Checks if the sent data matches the chapter and objective name on this class.
        /// </summary>
        /// <param name="chapter">Index of the chapter that must match a gate variant for that point in time.</param>
        /// <param name="objectiveName">The name of the objective that must match a gate variant for that point in time.</param>
        /// <returns>True if the sent data matches the chapter and objective name on this class.</returns>
        protected virtual bool ProgressionMatches(int chapter, string objectiveName) => 
            this.chapter == chapter && this.objectiveName == objectiveName;

        /// <summary>
        /// Checks whether the scene has actually been filled out.
        /// </summary>
        /// <returns>True if the scene name is not null or empty.</returns>
        protected virtual bool SceneNameValid() => !string.IsNullOrEmpty(sceneName);
    }
}
