//Author: Happy30
//Edited Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using System;
using UnityEngine;

namespace DREditor.EventObjects
{
    /// <summary>
    /// Serializable class for storing a position and a rotation.
    /// </summary>
    [Serializable]
    public class PosRot
    {
        /// <summary>
        /// Position of an object.
        /// </summary>
        public Vector3 Pos;

        /// <summary>
        /// Rotation of an object.
        /// </summary>
        public Quaternion Rot;


        public PosRot(Vector3 pos, Quaternion rot)
        {
            Pos = pos;

            Rot = rot;
        }

        /// <summary>
        /// Sets the position and rotation to zero.
        /// </summary>
        public void Clear()
        {
            Pos = Vector3.zero;

            Rot = Quaternion.Euler(Vector3.zero);
        }
    }
}