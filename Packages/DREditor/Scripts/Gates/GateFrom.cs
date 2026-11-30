//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using System;
using UnityEngine;

namespace DREditor.Gates
{
    /// <summary>
    /// Class implementation for a gate coupled with a position and rotation, <br/>
    /// so the game knows where to place the player when coming from the specified gate.
    /// </summary>
    [Serializable]
    public class GateFrom : IFromLocation
    {
        /// <summary>
        /// The gate the player must be coming from in order to place them at the specified position and rotation.
        /// </summary>
        [Tooltip("The gate the player must be coming from in order to place them at the specified position and rotation.")]
        [SerializeField] protected GateBase gateFrom = null;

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
        public virtual IGate Gate => gateFrom;

        /// <inheritdoc/>
        public virtual Vector3 Position => position;

        /// <inheritdoc/>
        public virtual Vector3 Rotation => rotation;


        public GateFrom() { }

        public GateFrom(GateBase gateFrom, Vector3 position, Vector3 rotation)
        {
            this.gateFrom = gateFrom;

            this.position = position;

            this.rotation = rotation;
        }
    }
}
