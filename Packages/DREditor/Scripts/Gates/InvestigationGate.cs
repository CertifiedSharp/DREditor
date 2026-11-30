//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using System;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

namespace DREditor.Gates
{
    /// <summary>
    /// Handles directing the player to a specific scene during a specific chapter, ONLY during deadly life.
    /// </summary>
    [MovedFrom(true, sourceClassName: "InvGate")]
    [Serializable]
    public class InvestigationGate : GateVariantBase
    {
        /// <summary>
        /// The chapter index that corresponds with the scene name.
        /// </summary>
        [Header("Handles directing the player to a specific scene during a specific chapter, ONLY during deadly life.")]
        [Divider]
        [Tooltip("The chapter index that corresponds with the scene name.")]
        [SerializeField] protected int chapter;

        /// <summary>
        /// The name of the scene to direct the player to based off this variant's point in time in the game.
        /// </summary>
        [Tooltip("The name of the scene to direct the player to based off this variant's point in time in the game.")]
        [SerializeField] protected string sceneName;


        /// <summary>
        /// The name of the scene to direct the player to based off this variant's point in time in the game.
        /// </summary>
        public virtual string SceneName => sceneName;


        /// <inheritdoc/>
        public override bool IsGateFor(string scene) => sceneName == scene;

        /// <inheritdoc/>
        public override bool IsVariantDuring(int chapter, string objectiveName, out string sceneName)
        {
            bool result = this.chapter == chapter;

            sceneName = result ? this.sceneName : null;

            return result;
        }
    }
}
