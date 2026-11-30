//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
namespace DREditor.Gates
{
    /// <summary>
    /// Interface that implements a gate coupled with a position and rotation, <br/>
    /// so the game knows where to place the player when coming from the specified gate.
    /// </summary>
    public interface IFromLocation : ISpawnPoint
    {
        /// <summary>
        /// The gate the player must be coming from in order to place them at the specified position and rotation.
        /// </summary>
        IGate Gate { get; }
    }
}
