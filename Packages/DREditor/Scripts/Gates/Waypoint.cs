//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using System;
using UnityEngine;

namespace DREditor.Gates
{
    /// <summary>
    /// Simple Implementation of <see cref="ISpawnPoint"/> intended to be used for fast travel teleport positions.
    /// </summary>
    [Serializable]
    public class Waypoint : ISpawnPoint
    {
        /// <summary>
        /// The position to spawn the player at.
        /// </summary>
        [Tooltip("The position to spawn the player at.")]
        [SerializeField] protected Vector3 position;

        /// <summary>
        /// The rotation as euler angles to spawn the player at.
        /// </summary>
        [Tooltip("The rotation as euler angles to spawn the player at.")]
        [SerializeField] protected Vector3 rotation;


        /// <inheritdoc/>
        public virtual Vector3 Position => position;

        /// <inheritdoc/>
        public virtual Vector3 Rotation => rotation;
    }
}
