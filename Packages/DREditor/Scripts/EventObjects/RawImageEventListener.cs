//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using UnityEngine;
using UnityEngine.UI;

namespace DREditor.EventObjects
{
    /// <summary>
    /// When a global value event containing a texture is invoked, updates a raw image with that texture.
    /// </summary>
    public class RawImageEventListener : TextureWithEventListener
    {
        /// <summary>
        /// Whether to immediately set the texture on awake.
        /// </summary>
        [Header("When a global value event containing a texture is invoked, updates a raw image with that texture.")]
        [Space]
        [Tooltip("Whether to immediately set the texture on awake.")]
        [SerializeField] protected bool setOnAwake = true;

        /// <summary>
        /// The raw image to have it's texture updated.
        /// </summary>
        [Tooltip("The raw image to have it's texture updated.")]
        [SerializeField] protected RawImage rawImage = null;


        protected virtual void Awake()
        {
            if (setOnAwake)
                OnEventChanged(textureWithEvent.Value);
        }

        /// <inheritdoc/>
        protected override void OnEventChanged(Texture2D changedValue)
        {
            base.OnEventChanged(changedValue);

            if (changedValue != null)
                rawImage.texture = changedValue;
        }
    }
}