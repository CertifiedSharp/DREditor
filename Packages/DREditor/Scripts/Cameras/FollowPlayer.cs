//Author: Happy30
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Cameras
{
    /// <summary>
    /// Calculator for moving this Game Object along the player transform.
    /// </summary>
    [ClassHeader(nameof(CameraBehaviourBase) + ", " + nameof(ICameraBehaviourUpdater) + nameof(ICameraUpdateFromPlayerPosition) + ", " +
        "\n\nCalculator for moving this Game Object along the player transform.")]
    public class FollowPlayer : CameraBehaviourBase, ICameraBehaviourUpdater, ICameraUpdateFromPlayerPosition
    {
        /// <summary>
        /// The player for this Game Object to follow.
        /// </summary>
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


        /// <summary>
        /// The player for this Game Object to follow.
        /// </summary>
        public virtual Transform Player => player;

        /// <summary>
        /// The camera height of the player, to visualize how tall the player is.
        /// </summary>
        public virtual float YOffset => yOffset;

        /// <summary>
        /// The rate at which the game object containing <see cref="FollowPlayer"/> follows the player.
        /// </summary>
        public virtual float FollowSpeedOmega => followSpeedOmega;


        /// <inheritdoc/>
        public virtual void CameraBehaviourUpdate() => Position = GetPlayerPosition();

        /// <summary>
        /// Gets the current position of the player with linear interpolation.
        /// </summary>
        /// <returns>The Vector3 position of the player.</returns>
        public virtual Vector3 GetPlayerPosition() => 
            Vector3.Lerp(transform.position, GetPlayerNoLerp(), FollowSpeedOmega * Time.deltaTime);

        /// <summary>
        /// Gets the current position of the player without linear interpolation.
        /// </summary>
        /// <returns>The Vector3 position of the player without linear interpolation.</returns>
        public virtual Vector3 GetPlayerNoLerp() => Player.position + Vector3.up * YOffset;


        /// <inheritdoc/>
        public virtual void OnSetPlayerPosition() => Position = GetPlayerNoLerp();
    }
}