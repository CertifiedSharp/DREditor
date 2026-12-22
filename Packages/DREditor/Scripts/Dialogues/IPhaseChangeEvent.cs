//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using System;

namespace DREditor.Dialogues
{
    /// <summary>
    /// Interface for processes that can change the current phase of the game.
    /// </summary>
    /// <typeparam name="T">The type of data/phase to be changed to.</typeparam>
    public interface IPhaseChangeEvent<T>
    {
        /// <summary>
        /// Event for when the current phase of the game changes to <typeparamref name="T"/>.
        /// </summary>
        event Action<T> PhaseChanged;
    }
}