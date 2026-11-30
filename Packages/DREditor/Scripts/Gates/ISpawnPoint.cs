//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using UnityEngine;

namespace DREditor.Gates
{
    /// <summary>
    /// Interface for data that contains a position and rotation to update the players transform.
    /// </summary>
    public interface ISpawnPoint
    {
        /// <summary>
        /// The position to spawn the player at.
        /// </summary>
        Vector3 Position { get; }

        /// <summary>
        /// The rotation as euler angles to spawn the player at.
        /// </summary>
        Vector3 Rotation { get; }
    }
}
