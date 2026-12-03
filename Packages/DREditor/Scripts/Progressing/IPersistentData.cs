//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using UnityEngine.Scripting.APIUpdating;

namespace DREditor.Progressing
{
    /// <summary>
    /// Interface for progression data that can be carried over or persist between things like chapter select.
    /// </summary>
    [MovedFrom(true, "DREditor.Progression")]
    public interface IPersistentData
    {
        /// <summary>
        /// Sends older persistent data over to the new instance of the data so that it can be copied over.
        /// </summary>
        /// <param name="persistentData">The data to be carried over.</param>
        void CarryOver(IPersistentData persistentData);
    }
}