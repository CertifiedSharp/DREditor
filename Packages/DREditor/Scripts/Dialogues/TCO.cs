//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using UnityEngine;

namespace DREditor.Dialogues
{
    /// <summary>
    ///
    /// </summary>
    [System.Serializable]
    public class TCO : ITCOData
    {
        /// <summary>
        /// 
        /// </summary>
        [SerializeField] protected float seatFocus;

        /// <summary>
        /// 
        /// </summary>
        [SerializeField] protected float height;

        /// <summary>
        /// 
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
            SeatFocus = s;

            Height = h;

            Distance = d;
        }
    }
}