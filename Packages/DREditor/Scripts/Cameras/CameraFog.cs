//Author: Happy30
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using DREditor.EventObjects;
using System.Collections;
using UnityEngine;

namespace DREditor.Cameras
{
    /// <summary>
    /// Handles fog rendering through global settings.
    /// </summary>
    [ClassHeader("Handles fog rendering through global settings.")]
    public class CameraFog : MonoBehaviour
    {
        /// <summary>
        /// Global event for the amount of fog density being rendered. (From 0-1)
        /// </summary>
        [Tooltip("Global event for the amount of fog density being rendered. (From 0-1)")]
        [SerializeField] protected ValueWithEvent<float, FloatEvent> fogDensity = null;

        /// <summary>
        /// Global event for the multiplier the game takes to reach the target <see cref="fogDensity"/>.
        /// </summary>
        [Tooltip("Global event for the multiplier the game takes to reach the target fog density.")]
        [SerializeField] protected ValueWithEvent<float, FloatEvent> fogDensityRate = null;


        protected virtual void Awake()
        {
            if (RenderSettings.fog)
                return;

            RenderSettings.fog = fogDensity.Value > 0;

            RenderSettings.fogDensity = fogDensity.Value;
        }

        protected virtual void OnEnable() => fogDensity.AddListener(OnFogDensityUpdated);

        protected virtual void OnDisable() => fogDensity.RemoveListener(OnFogDensityUpdated);

        /// <summary>
        /// Stops any active transitions then transitions to the newly update fog density over the course of the fog density rate.
        /// </summary>
        /// <param name="fogEnabledDensity">The newly updated fog density.</param>
        protected virtual void OnFogDensityUpdated(float fogEnabledDensity)
        {
            StopAllCoroutines();

            StartCoroutine(FogTransition());
        }

        /// <summary>
        /// Transitions to the newly update fog density over the course of the fog density rate.
        /// </summary>
        /// <remarks>I fucking hate math.</remarks>
        protected virtual IEnumerator FogTransition()
        {
            float targetDensity = Mathf.Clamp01(fogDensity.Value);

            if (Mathf.Approximately(RenderSettings.fogDensity, targetDensity))
                yield break;

            RenderSettings.fog = true;

            while (!Mathf.Approximately(RenderSettings.fogDensity, targetDensity))
            {
                RenderSettings.fogDensity = Mathf.MoveTowards(RenderSettings.fogDensity, targetDensity, fogDensityRate.Value * Time.deltaTime);

                yield return null;
            }

            RenderSettings.fogDensity = targetDensity;

            if (RenderSettings.fogDensity <= 0f)
                RenderSettings.fog = false;
        }
    }
}
