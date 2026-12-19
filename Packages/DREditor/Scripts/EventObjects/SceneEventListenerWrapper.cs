//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor.

namespace DREditor.EventObjects
{
    /// <summary>
    /// An instantiatable class that wraps a function response as a <see cref="ISceneEventListener"/>.
    /// </summary>
    /// <remarks>Useful for situations where an event listener must subscribe to multiple scene events.</remarks>
    public class SceneEventListenerWrapper : ISceneEventListener
    {
        /// <summary>
        /// The action to invoke when the scene event is raised.
        /// </summary>
        private readonly System.Action _action;


        public SceneEventListenerWrapper(System.Action action) => _action = action;


        /// <inheritdoc/>
        public virtual void OnEventRaised() => _action();
    }
}