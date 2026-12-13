//Author: Happy30
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using System;
using UnityEngine;

namespace DREditor.EventObjects
{
    /// <summary>
    /// Value with event to globally control positions and rotations.
    /// </summary>
    [Serializable]
    [CreateAssetMenu(menuName = "DREditor/Event Objects/Transform", fileName = "New Transform")]
    public class TransformWithEvent : ValueWithEvent<PosRot, TransformEvent>
    {
        /// <inheritdoc/>
        public override void Init()
        {
            if (debug)
                UnityEngine.Debug.Log("REPORT: " + name + "'s value Initialized to: " + InitialValue.Pos);

            base.Init();
        }

        /// <inheritdoc/>
        public override void SetValue(PosRot x)
        {
            base.SetValue(x);

            if (debug)
                UnityEngine.Debug.Log("REPORT: " + name + "'s value Initialized to: " + x.Pos);
        }


        /// <summary>
        /// Updates the events active position.
        /// </summary>
        /// <param name="position">The updated position to broadcast to the event.</param>
        public virtual void SetValuePosition(Vector3 position) => SetValue(new(position, Value.Rot));

        /// <summary>
        /// Clears the transform values to zero.
        /// </summary>
        /// <remarks>Known to be called from scene/unity events.</remarks>
        public void Clear() => Value.Clear();
    }
}