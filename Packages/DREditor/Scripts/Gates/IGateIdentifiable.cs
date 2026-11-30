//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
namespace DREditor.Gates
{
    /// <summary>
    /// Interface for objects that contain or are a gate and establishing verification for it.
    /// </summary>
    public interface IGateIdentifiable
    {
        /// <summary>
        /// Checks whether the object implementing this class contains the gate data for the specified scene.
        /// </summary>
        /// <param name="scene">The scene we're trying to match a gate to.</param>
        /// <returns>True if this object is the gate that directs to <paramref name="scene"/>.</returns>
        bool IsGateFor(string scene);
    }
}
