//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
namespace DREditor.Gates
{
    /// <summary>
    /// Interface that contains data for diverting the scene the player moves to based on a specific point in time.
    /// </summary>
    public interface IGateVariant
    {
        /// <summary>
        /// Gets the name of the scene to direct the player to based off of the point in time in the game.
        /// </summary>
        /// <param name="chapter">Index of the chapter that must match a gate variant for that point in time.</param>
        /// <param name="objectiveName">The name of the objective that must match a gate variant for that point in time.</param>
        /// <param name="sceneName">The name of the scene to direct the player to based off of the point in time in the game.</param>
        /// <returns>True if the scene was successfully found.</returns>
        bool IsVariantDuring(int chapter, string objectiveName, out string sceneName);
    }
}
