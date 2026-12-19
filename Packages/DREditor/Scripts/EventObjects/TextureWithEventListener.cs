//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using UnityEngine;
using UnityEngine.Events;

namespace DREditor.EventObjects
{
    /// <summary>
    /// Invokes a unity event passing a Texture when a global value event containing a texture is invoked.
    /// </summary>
    public class TextureWithEventListener : MonoBehaviour
    {
        /// <summary>
        /// The global texture event to listen to.
        /// </summary>
        [Header("Invokes a unity event passing a Texture when a global value event containing a texture is invoked.")]
        [Space]
        [Tooltip("The global texture event to listen to.")]
        [SerializeField] protected TextureWithEvent textureWithEvent = null;


        /// <summary>
        /// The unity event invoked when the events texture changes.
        /// </summary>
        [Header("The unity event invoked when the events texture changes.")]
        [SerializeField] protected UnityEvent<Texture2D> onTextureChanged = null;


        protected virtual void OnEnable() => textureWithEvent.AddListener(OnEventChanged);

        protected virtual void OnDisable() => textureWithEvent.RemoveListener(OnEventChanged);

        /// <summary>
        /// Invokes the <see cref="onTextureChanged"/> event passing the <paramref name="changedValue"/>.
        /// </summary>
        /// <param name="changedValue">The texture to pass to the event.</param>
        protected virtual void OnEventChanged(Texture2D changedValue) => onTextureChanged?.Invoke(changedValue);
    }
}