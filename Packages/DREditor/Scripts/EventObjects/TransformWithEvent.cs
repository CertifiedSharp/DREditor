//Author: Happy30
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using System;
using UnityEngine;

namespace DREditor.EventObjects
{
    /// <summary>
    /// ValueWithEvent to globally control positions and rotations.
    /// </summary>
    [Serializable]
    [CreateAssetMenu(menuName = "DREditor/Event Objects/Transform", fileName = "New Transform")]
    public class TransformWithEvent : ValueWithEvent<PosRot, TransformEvent>
    {
        /// <summary>
        /// Clears the transform values to zero.
        /// </summary>
        /// <remarks>Known to be called from scene/unity events.</remarks>
        public void Clear() => Value.Clear();
    }
}