//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DREditor.Gates
{
    /// <summary>
    /// Database for all the locations a player can travel to throughout the game.
    /// </summary>
    [System.Serializable]
    [ClassHeader("Database for all the locations a player can travel to throughout the game.")]
    [CreateAssetMenu(menuName = "DREditor/Gates/Database", fileName = "GateDatabase")]
    public class GateDatabase : ScriptableObject
    {
        /// <summary>
        /// List of all the locations a player can travel to throughout the game.
        /// </summary>
        [Tooltip("List of all the locations a player can travel to throughout the game.")]
        public List<GateBase> Areas = new();

        /// <summary>
        /// List of scenes that the game does not have gates for but should still allow the player to enter them.GYM_MainMenu
        /// </summary>
        [Tooltip("List of scenes that the game does not have gates for but should still allow the player to enter them.")]
        [SerializeField]
        protected List<string> gatelessLocations = new()
        {
            "GYM_MainMenu", "GYM_Start", "GYM_PrepTrial", "GYM_Trial", "GYM_SavePoint"
        };


        /// <summary>
        /// Retrieves a gate that corresponds to the specified name of the <paramref name="scene"/>. <br/>
        /// If <paramref name="scene"/> is not filled, then the name of the currently active scene is used.
        /// </summary>
        /// <param name="scene">The name of the scene used for seaching for the gate.</param>
        /// <returns>The gate that corresponds to the specified name of the <paramref name="scene"/>, otherwise null.</returns>
        public virtual GateBase GetArea(string scene = "")
        {
            if (string.IsNullOrEmpty(scene))
                scene = SceneManager.GetActiveScene().name;

            foreach (GateBase gate in Areas)
                if (gate.IsGateFor(scene))
                    return gate;

            if (!gatelessLocations.Contains(scene))
                UnityEngine.Debug.LogWarning($"ALERT: Gateway could not be found for {scene}! " +
                    $"Make sure that the name spelling is correct and that the scene has been referenced in the unity builder!");

            return null;
        }

        /// <summary>
        /// Checks if the database contains a gate that's scene matches <paramref name="scene"/>.
        /// </summary>
        /// <param name="scene">The scene name being searched for.</param>
        /// <returns>True if the database contains a gate that's scene matches <paramref name="scene"/>.</returns>
        public virtual bool Contains(string scene)
        {
            foreach (GateBase gate in Areas)
                if (gate != null && gate.ToAreaName == scene)
                    return true;

            return false;
        }

        /// <summary>
        /// Gets the scene name of every gate in the database.
        /// </summary>
        /// <returns>String array of every gate in the database.</returns>
        public virtual string[] GetGateNames()
        {
            List<string> names = new();

            foreach(GateBase gate in Areas)
                names.Add(gate.ToAreaName);

            return names.ToArray();
        }
    }
}