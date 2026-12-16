//Author: Happy30
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using DREditor.EventObjects;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Cameras
{
    /// <summary>
    /// Controls a collection of behaviours depending on states for player behaviour.
    /// </summary>
    [ClassHeader(nameof(IPlayerBehaviourController) +
        "\n\nControls a collection of behaviours depending on states for player behaviour.")]
    public class ControlMonobehaviours : MonoBehaviour, IPlayerBehaviourController
    {
        /// <summary>
        /// When true, logs the active state (ThreeD or TPFD) to the console every time behaviours are updated.
        /// </summary>
        [Header("Debugging")]
        [Divider]
        [Tooltip("When true, logs the active state (ThreeD or TPFD) to the console every time behaviours are updated.")]
        [FormerlySerializedAs("DebugOn")]
        [SerializeField] protected bool debugOn = true;


        /// <summary>
        /// Global event for whether the player is currently in a menu that isn't the pause menu.
        /// </summary>
        [Header("Global Events")]
        [Divider]
        [Tooltip("Global event for whether the player is currently in a menu that isn't the pause menu.")]
        [FormerlySerializedAs("InMenu")]
        [SerializeField] protected BoolWithEvent inMenu = null;

        /// <summary>
        /// Global event for whether the player is currently in dialogue gameplay.
        /// </summary>
        [Tooltip("Global event for whether the player is currently in dialogue gameplay.")]
        [FormerlySerializedAs("InDialogue")]
        [SerializeField] protected BoolWithEvent inDialogue = null;

        /// <summary>
        /// Global event for whether the player is currently in TPFD Mode.
        /// </summary>
        [Tooltip("Global event for whether the player is currently in TPFD Mode.")]
        [FormerlySerializedAs("InTPFD")]
        [SerializeField] protected BoolWithEvent inTPFD = null;

        /// <summary>
        /// Global event for whether the game is in the loading process.
        /// </summary>
        [Tooltip("Global event for whether the game is in the loading process.")]
        [FormerlySerializedAs("InLoading")]
        [SerializeField] protected BoolWithEvent inLoading = null;


        /// <summary>
        /// The locally stored state for whether the game is in TPFD mode.
        /// </summary>
        [Header("Debug Viewing States")]
        [Divider]
        [Tooltip("The locally stored state for whether the game is in TPFD mode.")]
        [SerializeField] protected bool tpfdState = false;

        /// <summary>
        /// The state of whether input was disabled.
        /// </summary>
        [Tooltip("The state of whether input was disabled.")]
        [SerializeField] protected bool inputDisabled = false;

        /// <summary>
        /// The last recorded state of whether input was disabled.
        /// </summary>
        [Tooltip("The last recorded state of whether input was disabled.")]
        [SerializeField] protected bool lastDisabledState = false;


        /// <summary>
        /// The collection of behaviours that are responsible for different parts of the player.
        /// </summary>
        [Header("Behaviours")]
        [Divider]
        [Tooltip("The collection of behaviours that are responsible for different parts of the player.")]
        [FormerlySerializedAs("MonoBehaviours")]
        [SerializeField] protected List<MonoBehaviour> monoBehaviours = new();

        /// <summary>
        /// The designated script in the collection responsible for controlling the camera in TPFD mode.
        /// </summary>
        /// <remarks>The PnC Camera.</remarks>
        [Tooltip("The designated script in the collection responsible for controlling the camera in TPFD mode.")]
        [FormerlySerializedAs("TPFDScript")]
        [SerializeField] protected MonoBehaviour tpfdScript = null;

        /// <summary>
        /// The designated script in the collection responsible for moving the player.
        /// </summary>
        [Tooltip("The designated script in the collection responsible for moving the player.")]
        [FormerlySerializedAs("MovePlayer")]
        [SerializeField] protected MonoBehaviour movePlayer = null;

        /// <summary>
        /// The designated script in the collection responsible for selection detection. Filled from other script(s).
        /// </summary>
        [Tooltip("The designated script in the collection responsible for selection detection. Filled from other script(s).")]
        [FormerlySerializedAs("RaycastScript")]
        [SerializeField] protected MonoBehaviour raycastScript;


        protected virtual void Update()
        {
            SetInputDisabled(InMenuOrDialogue());

            if (BehavioursShouldUpdate())
                UpdateBehaviours();
        }

        /// <summary>
        /// Checks if the player is in the menu or in dialogue.
        /// </summary>
        /// <returns>True if the player is in the menu or in dialogue.</returns>
        protected virtual bool InMenuOrDialogue() => inMenu.Value || inDialogue.Value;

        /// <summary>
        /// Checks if the collection of behaviours should update.
        /// </summary>
        /// <returns>True if the collection of behaviours should update.</returns>
        protected virtual bool BehavioursShouldUpdate() => !inLoading.Value &&
            (inputDisabled != lastDisabledState || tpfdState != inTPFD.Value ||
            (tpfdScript.enabled != inTPFD.Value && !inDialogue.Value && !inMenu.Value));

        /// <summary>
        /// Updates the collection of behaviours based on the state of the game.
        /// </summary>
        protected virtual void UpdateBehaviours()
        {
            if (!inTPFD.Value)
                ApplyThreeDModeState();
            else
                ApplyTPFDModeState();

            SetLastDisabledState(inputDisabled);

            UpdateTPFDState();
        }

        /// <summary>
        /// Enables or Disables different behaviours in the collection for ThreeD Mode.
        /// </summary>
        protected virtual void ApplyThreeDModeState()
        {
            EnableBehaviours(!inputDisabled);

            EnableTPFD(false);

            Report("REPORT: Game should be in ThreeD mode. TPFD Value is: " + inTPFD.Value);
        }

        /// <summary>
        /// Enables or Disables different behaviours in the collection for TPFD Mode.
        /// </summary>
        protected virtual void ApplyTPFDModeState()
        {
            EnableBehaviours(false);

            EnableTPFD(!inputDisabled);

            EnableRaycast(!inputDisabled);

            EnableScript(movePlayer, false);

            Report($"REPORT: Game should be in TPFD mode. TPFD Value is: {inTPFD.Value}");
        }

        /// <summary>
        /// Logs a message to the console if <see cref="debugOn"/> is true.
        /// </summary>
        /// <param name="message">The message to log to the console.</param>
        protected virtual void Report(string message)
        {
            if (debugOn)
                Debug.Log(message);
        }

        /// <summary>
        /// Sets <see cref="tpfdState"/> to the value of the global <see cref="inTPFD"/>.
        /// </summary>
        protected virtual void UpdateTPFDState() => tpfdState = inTPFD.Value;


        /// <inheritdoc/>
        public virtual void EnableBehaviours(bool enabled)
        {
            for (int i = 0; i < monoBehaviours.Count; i++)
                EnableScript(monoBehaviours[i], enabled);
        }

        /// <inheritdoc/>
        public virtual void EnableTPFD(bool enabled) => EnableScript(tpfdScript, enabled);

        /// <inheritdoc/>
        public virtual void EnableRaycast(bool enabled) => EnableScript(raycastScript, enabled);

        /// <summary>
        /// Sets the behaviours enabled state to <paramref name="enabled"/>.
        /// </summary>
        /// <param name="script">The script to set it's enabled state to <paramref name="enabled"/>.</param>
        /// <param name="enabled">Whether to enable or disabled the behaviour.</param>
        protected virtual void EnableScript(MonoBehaviour script, bool enabled)
        {
            if (script != null)
                script.enabled = enabled;
        }

        /// <inheritdoc/>
        public virtual void SetInputDisabled(bool enabled) => inputDisabled = enabled;

        /// <inheritdoc/>
        public virtual void SetLastDisabledState(bool enabled) => lastDisabledState = enabled;

        /// <inheritdoc/>
        public virtual void SetRaycastScript(MonoBehaviour raycastScript)
        {
            if (this.raycastScript == null)
            {
                this.raycastScript = raycastScript;

                monoBehaviours.Add(raycastScript);
            }
        }
    }
}