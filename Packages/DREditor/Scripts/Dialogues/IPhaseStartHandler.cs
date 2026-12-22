//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using System.Collections;

namespace DREditor.Dialogues
{
    /// <summary>
    /// Interface for systems that respond to a new phase starting.
    /// </summary>
    public interface IPhaseStartHandler
    {
        /// <summary>
        /// The designated ID for a phase.
        /// </summary>
        /// <remarks>Default IDs: Investigation = 0, FTE = 1</remarks>
        int ID { get; }


        /// <summary>
        /// Coroutine to transition to a new phase.
        /// </summary>
        /// <param name="start">The data for the new phase being moved to.</param>
        IEnumerator OnPhaseStart(StartInvestigation start);

        /// <summary>
        /// Functionality to call specifically after the room has been loaded during phase changing.
        /// </summary>
        /// <remarks>Usually to change state values.</remarks>
        void AfterLoadingRoom();
    }
}