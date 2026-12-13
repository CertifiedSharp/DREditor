//Author: Happy30
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using DREditor.EventObjects;
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Cameras
{
    /// <summary>
    /// Calculator for moving the target camera's position along the player transform.
    /// </summary>
    [ClassHeader(nameof(CameraUpdaterBase) +
        "\n\nCalculator for moving the target camera's position along the player transform.")]
    public class FollowPlayer : CameraUpdaterBase
    {
        /// <summary>
        /// Global event for assigning the players position when entering a room.
        /// </summary>
        [Tooltip("Global event for assigning the players position when entering a room.")]
        [SerializeField] protected TransformWithEvent playerSpawnPoint = null;


        /// <summary>
        /// The player for this Game Object to follow.
        /// </summary>
        [Header("Follow Player")]
        [Divider]
        [Tooltip("The player for this Game Object to follow.")]
        [FormerlySerializedAs("Player")]
        [SerializeField] protected Transform player;
        
        /// <summary>
        /// The camera height of the player, to visualize how tall the player is.
        /// </summary>
        [Tooltip("The camera height of the player, to visualize how tall the player is.")]
        [FormerlySerializedAs("YOffset")]
        [SerializeField] protected float yOffset = 0.75f;

        /// <summary>
        /// The rate at which the game object containing <see cref="FollowPlayer"/> follows the player.
        /// </summary>
        [Tooltip("The rate at which the game object containing " + nameof(FollowPlayer) + " follows the player.")]
        [FormerlySerializedAs("FollowSpeedOmega")]
        [SerializeField] protected float followSpeedOmega = 8;


        /// <inheritdoc/>
        public override void CameraBehaviourUpdate() => Position = GetPlayerPosition();

        /// <summary>
        /// Gets the current position of the player with linear interpolation.
        /// </summary>
        /// <returns>The Vector3 position of the player.</returns>
        protected virtual Vector3 GetPlayerPosition() => 
            Vector3.Lerp(transform.position, GetPlayerNoLerp(), followSpeedOmega * Time.deltaTime);

        /// <summary>
        /// Gets the current position of the player without linear interpolation.
        /// </summary>
        /// <returns>The Vector3 position of the player without linear interpolation.</returns>
        protected virtual Vector3 GetPlayerNoLerp() => player.position + Vector3.up * yOffset;


        /// <summary>
        /// Updates the camera position when a scene event for the players position being changed has invoked.
        /// </summary>
        /// <remarks>Called from Scene Event Listener OnSetPlayerState Scene Event at a priority of 1.</remarks>
        public virtual void OnSetPlayerPosition()
        {
            if (playerSpawnPoint.Value.Pos != Vector3.zero)
                Position = GetPlayerNoLerp();
        }
    }
}