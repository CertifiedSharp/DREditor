//Author: Happy30
//Edited by: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
#if FMOD_UNITY
using FMODUnity;
#endif
using DREditor.EventObjects;
using System.Collections;
using UnityEngine;

namespace DREditor.Cameras
{
    /// <summary>
    /// Plays footstep audio in response to a scene event being invoked.
    /// </summary>
    [ClassHeader(nameof(SceneEventListener) +
        "\n\nPlays footstep audio in response to a scene event being invoked." +
        "\nScene Event should be PlayerStep.")]
    public class PlayerFootsteps : SceneEventListener
    {
#if FMOD_UNITY
        /// <summary>
        /// FMOD Audio source to play the footstep audio.
        /// </summary>
        [Header("Settings")]
        [Divider]
        [Tooltip("FMOD Audio source to play the footstep audio.")]
        [SerializeField] protected StudioEventEmitter AudioSource;
#else
		/// <summary>
        /// Unity Audio source to play the footstep audio.
        /// </summary>
        [Tooltip("Unity Audio source to play the footstep audio.")]
        [SerializeField] protected AudioSource AudioSource;

        /// <summary>
        /// Array of different step sound clips.
        /// </summary>
        [Tooltip("Array of different step sound clips.")]
        [SerializeField] protected AudioClip[] StepSounds;
        
        /// <summary>
        /// Global event for whether the player is currently running.
        /// </summary>
        [Tooltip("Global event for whether the player is currently running.")]
        [FormerlySerializedAs("Running")]
        [SerializeField] protected BoolWithEvent running;

        /// <summary>
        /// The volume at which to play the step sfx.
        /// </summary>
        [Tooltip("The volume at which to play the step sfx.")]
        [Range(-20, 80)]
        [SerializeField] protected float Volume;
#endif
        /// <summary>
        /// Time in seconds waited before footstep audio can be played.
        /// </summary>
        [Tooltip("Time in seconds waited before footstep audio can be played.")]
        [SerializeField] protected float cooldownDuration = 0.1f;


        /// <summary>
        /// Whether or not the ability to play footstep audio is on cooldown.
        /// </summary>
        protected bool onCooldown;


        protected override void OnResponseInvoked()
        {
            Step();

            base.OnResponseInvoked();
        }

        /// <summary>
        /// Plays the audio for a footstep then starts a cooldown timer.
        /// </summary>
        protected virtual void Step()
        {
            if (onCooldown) 
                return;
#if FMOD_UNITY
            AudioSource.Play();

            onCooldown = true;

            StartCoroutine(Cooldown());
#else
            var sound = StepSounds[Random.Range(0, StepSounds.Length - 1)];

            var pitch = Random.Range(0.9f, 1.1f);

            AudioSource.pitch = pitch;

            AudioSource.clip = sound;

            AudioSource.volume = running.Value ? Volume : Volume / 3f;
#endif
        }

        /// <summary>
        /// Waits for the cooldown to expire then updates the state.
        /// </summary>
        protected virtual IEnumerator Cooldown()
        {
            yield return new WaitForSeconds(cooldownDuration);

            onCooldown = false;
        }
    }
}