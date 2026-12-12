//Author: Happy30
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using System;
using DREditor.EventObjects;
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Cameras
{
    /// <summary>
    /// Moves the head of the camera as the player moves to create a headbobbing effect.
    /// </summary>
    [ClassHeader(nameof(CameraBehaviourBase) + ", " + nameof(ICameraBehaviourUpdater) +
        "\n\nMoves the head of the camera as the player moves to create a headbobbing effect.")]
    public class Headbobbing : CameraBehaviourBase, ICameraBehaviourUpdater
    {
        /// <summary>
        /// The character controller of the player moving.
        /// </summary>
        [Tooltip("The character controller of the player moving.")]
        [FormerlySerializedAs("Controller")]
        [SerializeField] protected CharacterController characterController;


        /// <summary>
        /// Global event for whether the player is currently running.
        /// </summary>
        [Header("Events")]
        [Divider]
        [Tooltip("Global event for whether the player is currently running.")]
        [FormerlySerializedAs("Running")]
        [SerializeField] protected BoolWithEvent running;

        /// <summary>
        /// Global event for whether the player is currently in dialogue gameplay.
        /// </summary>
        [Tooltip("Global event for whether the player is currently in dialogue gameplay.")]
        [FormerlySerializedAs("InDialogue")]
        [SerializeField] protected BoolWithEvent inDialogue = null;

        /// <summary>
        /// Global Event for signaling the player has taken a step.
        /// </summary>
        [Tooltip("Global Event for signaling the player has taken a step.")]
        [FormerlySerializedAs("PlayerStep")]
        [SerializeField] protected SceneEvent playerStep;


        /// <summary>
        /// Global event for whether the headbobbing setting in the game options is enabled.
        /// </summary>
        [Header("Settings")]
        [Divider]
        [Tooltip("Global event for whether the headbobbing setting in the game options is enabled.")]
        [SerializeField] protected ValueWithEvent<bool, BoolEvent> headbobbing = null;

        /// <summary>
        /// If the <see cref="headbobbing"/> setting is missing or removed, uses this to determine whether headbobbing is enabled for the game.
        /// </summary>
        [Tooltip("If the headbobbing setting is missing or removed, uses this to determine whether headbobbing is enabled for the game.")]
        [SerializeField] protected bool fallbackBobbingSetting = true;

        /// <summary>
        /// The rate at which to move the head as it bobs.
        /// </summary>
        [Tooltip("The rate at which to move the head as it bobs.")]
        [Range(5f, 20f)]
        [SerializeField] protected float bobSpeed = 10f;

        /// <summary>
        /// The base level to move the head by.
        /// </summary>
        [Tooltip("The base level to move the head by.")]
        [Range(0f, 3f)]
        [SerializeField] protected float bobAmount = 0.23f;

        /// <summary>
        /// The number used to multiply calculations to speed up headbobbing when running.
        /// </summary>
        [Tooltip("The number used to multiply calculations to speed up headbobbing when running.")]
        [SerializeField] protected float runningMultiplier = 2;


        /// <summary>
        /// Two Times Pi.
        /// </summary>
        protected readonly float TwoPi = Mathf.PI * 2f;


        /// <summary>
        /// The tracked timer value to guide the head transform along the sine wave to create the headbobbing.
        /// </summary>
        protected float timer;


        /// <summary>
        /// Uses either the global event headbobbing setting or the fallback to indicate whether this behaviour is enabled.
        /// </summary>
        protected virtual bool HeadbobbingEnabled => headbobbing != null ?
            headbobbing.Value : fallbackBobbingSetting;

        /// <summary>
        /// The rate at which to move the head as it bobs.
        /// </summary>
        protected virtual float BobSpeed => bobSpeed * RunningMultiplier;

        /// <summary>
        /// The base level to move the head by.
        /// </summary>
        protected virtual float BobAmount => bobAmount * RunningMultiplier;

        /// <summary>
        /// The number used to multiply calculations to speed up headbobbing when running.
        /// </summary>
        protected virtual float RunningMultiplier => running.Value ? runningMultiplier : 1f;

        /// <summary>
        /// Gets the next piece of the sine wave from the current timer value, then updates the timer accordingly.
        /// </summary>
        protected virtual float Waveslice
        {
            get
            {
                float waveslice = Mathf.Sin(timer);

                UpdateTimer();

                return waveslice;
            }
        }


        /// <inheritdoc/>
        public virtual void CameraBehaviourUpdate()
        {
            if (HeadbobbingEnabled)
                Position += new Vector3(0, EvaluateYBobAmount(), 0);
        }


        /// <summary>
        /// Gets the next y update change for the current frame of the headbob.
        /// </summary>
        /// <returns>Float of the next y update change for the current frame of the headbob.</returns>
        protected virtual float EvaluateYBobAmount() => ProcessShouldBeSkipped() ? 0 : GetYBobAmount();

        /// <summary>
        /// Evaluates whether the headbobbing process should be skipped.
        /// </summary>
        /// <returns>True if the headbobbing process should be skipped.</returns>
        protected virtual bool ProcessShouldBeSkipped() => PlayerOnInvalidHeadbobState() || TimerResetOnPlayerNotMoving();

        /// <summary>
        /// Evaluates whether the game is in a state where headbobbing should not be applied this frame.
        /// </summary>
        /// <returns>True if the game is in a state where headbobbing should not be applied this frame.</returns>
        protected virtual bool PlayerOnInvalidHeadbobState() => inDialogue.Value;

        /// <summary>
        /// Evaluates whether the player is not moving (and therefore the timer is reset).
        /// </summary>
        /// <returns>True if the player is not moving (and therefore the timer is reset).</returns>
        protected virtual bool TimerResetOnPlayerNotMoving()
        {
            bool playerNotMoving = PlayerNotMoving();

            if (playerNotMoving)
                ResetTimer();

            return playerNotMoving;
        }

        /// <summary>
        /// Evaluates whether the player is not moving.
        /// </summary>
        /// <returns>True if the player is not moving.</returns>
        protected virtual bool PlayerNotMoving() => characterController.velocity.magnitude < 0.01f;

        /// <summary>
        /// If the timer is past the thereshold invokes the player step event and resets the timer.
        /// </summary>
        protected virtual void ResetTimer()
        {
            if (Math.Abs(timer) > 0.01f)
                playerStep.Raise();

            timer = 0.0f;
        }

        /// <summary>
        /// Updates the timer then raises the event that the player took a step.
        /// </summary>
        protected virtual void UpdateTimer()
        {
            timer += BobSpeed * Time.deltaTime;

            if (timer > TwoPi)
            {
                timer %= TwoPi;

                playerStep.Raise();
            }
        }

        /// <summary>
        /// Gets the next y update change for the current frame of the headbob.
        /// </summary>
        /// <returns>Float of the next y update change for the current frame of the headbob.</returns>
        protected virtual float GetYBobAmount()
        {
            float headbobTranslateChange = Waveslice * (BobAmount / 100);

            float playerMovement = Mathf.Clamp(characterController.velocity.magnitude, 0.0f, 1.0f);

            return playerMovement * headbobTranslateChange;
        }
    }
}