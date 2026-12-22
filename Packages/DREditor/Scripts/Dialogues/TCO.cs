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
        [SerializeField] protected bool enabled;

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


        /// <summary>
        /// 
        /// </summary>
        public virtual bool Enabled { get => enabled; set => enabled = value; }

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


        public void SetEnabled(bool enabled) => this.Enabled = enabled;

        public void SetSeat(float seatFocus) => this.SeatFocus = seatFocus;

        public void SetHeight(float height) => this.Height = height;

        public void SetDistance(float distance) => this.Distance = distance;
    }
}