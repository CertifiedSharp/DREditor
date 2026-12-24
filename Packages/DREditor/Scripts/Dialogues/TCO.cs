//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using UnityEngine;

namespace DREditor.Dialogues
{
    /// <summary>
    /// Data class for default trial camera override data.
    /// </summary>
    [System.Serializable]
    public class TCO : ITCOData
    {
        /// <summary>
        /// The seat value the camera is focused on.
        /// </summary>
        [SerializeField] protected float seatFocus;

        /// <summary>
        /// The height offset of the trial camera.
        /// </summary>
        [SerializeField] protected float height;

        /// <summary>
        /// The seat radius for calculating the angle that a seat focus looks at if the radius is locked.
        /// </summary>
        [SerializeField] protected float distance;


        /// <inheritdoc/>
        public virtual float SeatFocus { get => seatFocus; set => seatFocus = value; }

        /// <inheritdoc/>
        public virtual float Height { get => height; set => height = value; }

        /// <inheritdoc/>
        public virtual float Distance { get => distance; set => distance = value; }


        public TCO() { }

        public TCO(float s, float h, float d)
        {
            seatFocus = s;

            height = h;

            distance = d;
        }
    }
}