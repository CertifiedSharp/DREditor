//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden

namespace DREditor.Gates
{
    /// <summary>
    /// Interface for an object that contains gate variants and their retrieval.
    /// </summary>
    public interface IGateVariantContainer
    {
        /// <summary>
        /// Gets the name of the scene to direct the player to based off of the point in time in the game.
        /// </summary>
        /// <param name="chapter">Index of the chapter that must match a gate variant for that point in time.</param>
        /// <param name="objectiveName">The name of the objective that must match a gate variant for that point in time.</param>
        /// <returns>The name of the scene to direct the player to based off of the point in time in the game.</returns>
        string GetGateVariantDuring(int chapter, string objectiveName);
    }
}
