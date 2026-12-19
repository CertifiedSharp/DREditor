//Author: Happy30
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor.

namespace DREditor.EventObjects
{
    /// <summary>
    /// Interface for behaviours that listen to when a scene event is invoked and does something as a response.
    /// </summary>
    public interface ISceneEventListener
    {
        /// <summary>
        /// Work to be done when the scene event this script subscribed to invokes.
        /// </summary>
        void OnEventRaised();
    }
}