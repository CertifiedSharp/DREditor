//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
namespace DREditor.Gates
{
    /// <summary>
    /// Data that represents a specific scene in the game.
    /// </summary>
    public interface IGate
    {
        /// <summary>
        /// The name of the scene that this gate will take the player to.
        /// </summary>
        string ToAreaName { get; set; }
    }
}
