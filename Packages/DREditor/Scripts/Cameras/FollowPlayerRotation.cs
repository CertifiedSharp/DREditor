//Author: Happy30
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using DREditor.EventObjects;
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Cameras
{
    /// <summary>
    /// Calculator for moving the target camera's rotation along the player transform.
    /// </summary>
    public abstract class FollowPlayerRotation : CameraUpdaterBase
    {
        /// <summary>
        /// The player for this Game Object to follow.
        /// </summary>
        [Header("Follow Player Rotation")]
        [Divider]
        [Tooltip("The player for this Game Object to follow.")]
        [FormerlySerializedAs("Player")]
        [SerializeField] protected Transform player;


        /// <summary>
        /// Global event for assigning the players position when entering a room.
        /// </summary>
        [Header("Events")]
        [Divider]
        [Tooltip("Global event for assigning the players position when entering a room.")]
        [SerializeField] protected TransformWithEvent playerSpawnPoint = null;

        /// <summary>
        /// Global event for whether the game is currently loading a save file.
        /// </summary>
        [Tooltip("Global event for whether the game is currently loading a save file.")]
        [SerializeField] protected BoolWithEvent isLoadingFile = null;

        /// <summary>
        /// Global event for the mouse absolute value transform.
        /// </summary>
        [Tooltip("Global event for the mouse absolute value transform.")]
        [SerializeField] protected TransformWithEvent mouseAbs = null;


        /// <inheritdoc/>
        public override void CameraBehaviourUpdate() => ApplyRotation(applyInput: true);


        /// <summary>
        /// Updates the camera rotation when a scene event for the players position being changed has invoked.
        /// </summary>
        /// <remarks>Called from Scene Event Listener OnSetPlayerState Scene Event at a priority of 1.</remarks>
        public virtual void OnSetPlayerPosition()
        {
            if (playerSpawnPoint.Value.Pos != Vector3.zero)
                OnPlayerPositionUpdated();
        }

        /// <summary>
        /// Updates the core camera rotation as a response for when the players position is updated.
        /// </summary>
        protected virtual void OnPlayerPositionUpdated()
        {
            if (isLoadingFile.Value)
                SetCorePos(mouseAbs.Value.Pos);
            else
                SetCore();

            ApplyRotation(applyInput: false);
        }

        /// <summary>
        /// Updates the target camera transform's rotation.
        /// </summary>
        /// <param name="applyInput">Whether or not to apply the mouse input for the rotation of on this frame.</param>
        protected virtual void ApplyRotation(bool applyInput)
        {
            ApplyLocalRotation(applyInput);

            ApplyLocalEulerAngles();
        }

        /// <summary>
        /// Updates the target camera transform's euler angles.
        /// </summary>
        protected virtual void ApplyLocalEulerAngles() => 
            LocalEulerAngles = new Vector3(LocalEulerAngles.x, player.localEulerAngles.y, LocalEulerAngles.z);

        /// <summary>
        /// Updates the target camera transform's local rotation.
        /// </summary>
        /// <param name="applyInput">Whether or not to apply the mouse input for the rotation of on this frame.</param>
        protected abstract void ApplyLocalRotation(bool applyInput);

        /// <summary>
        /// Sets the core absolue value and smoothing vectors for the mouse to be used for rotation calculations.
        /// </summary>
        /// <param name="abs">Absolute value for the mouse position.</param>
        /// <param name="smooth">The new smooth mouse vector to set.</param>
        public abstract void SetCorePos(Vector2 abs, Vector2? smooth = null);

        /// <summary>
        /// Sets the core absolue value and smoothing vectors for the mouse to be used for rotation calculations <br/>
        /// based on the character body or the player global transform event.
        /// </summary>
        protected abstract void SetCore();
    }
}