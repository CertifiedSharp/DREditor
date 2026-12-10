//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using UnityEngine;

namespace DREditor.Cameras
{
    /// <summary>
    /// Interface for controlling a collection of behaviours and controlling states for the player.
    /// </summary>
    public interface IPlayerBehaviourController
    {
        /// <summary>
        /// Enables or Disables each behaviour in the controllers collection.
        /// </summary>
        /// <param name="enabled">Whether to enable or disable the behaviours.</param>
        void EnableBehaviours(bool enabled);

        /// <summary>
        /// Enables or Disables the designated script in the collection responsible for selection detection.
        /// </summary>
        /// <param name="enabled">Whether to enable or disable the behaviour.</param>
        void EnableRaycast(bool enabled);

        /// <summary>
        /// Enables or Disables the designated script in the collection responsible for controlling the camera during TPFD mode.
        /// </summary>
        /// <param name="enabled">Whether to enable or disable the behaviour.</param>
        void EnableTPFD(bool enabled);

        /// <summary>
        /// Sets the state for whether input should be disabled.
        /// </summary>
        /// <param name="enabled">Whether to enable or disable the setting.</param>
        void SetInputDisabled(bool enabled);

        /// <summary>
        /// Replaces the last recorded state of whether input was disabled.
        /// </summary>
        /// <param name="enabled">Whether to enable or disable the setting.</param>
        void SetLastDisabledState(bool enabled);

        /// <summary>
        /// Sets the designated script in the collection responsible for selection detection.
        /// </summary>
        /// <param name="raycastScript">The new script that will be used to deal with selection detection.</param>
        void SetRaycastScript(MonoBehaviour raycastScript);
    }
}