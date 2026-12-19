//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.EventObjects
{
    /// <summary>
    /// Base class that tracks and updates whether game input is allowed for behaviours that implement gameplay functionality. 
    /// <br/><br/>
    /// Example: Trial Minigame mechanics that require player input.
    /// </summary>
    public abstract class ControlledComponent : MonoBehaviour
    {
#if UNITY_EDITOR
        /// <summary>
        /// When true, activates controls on start for testing.
        /// </summary>
        /// <remarks>ALWAYS surround code using this value with #if UNITY_EDITOR!</remarks>
        [Tooltip("When true, activates controls on start for testing.")]
        [SerializeField] protected bool debug = false;
#endif
        /// <summary>
        /// When checked, assumes <see cref="inputAllowed"/> will be updated from means outside the script or handled within implementation.
        /// </summary>
        [Tooltip("When checked, assumes " + nameof(inputAllowed) + " will be updated from means outside the script or handled within implementation.")]
        [SerializeField] protected bool configureManually = false;

        /// <summary>
        /// The global event being updated and tracked to represent whether this implementations input is enabled or disabled. <br/>
        /// Do not assign this if <see cref="configureManually"/> is checked.
        /// </summary>
        [ShowIf("!" + nameof(ConfiguredManually))]
        [FormerlySerializedAs("caInputAllowed")]
        [Tooltip("The global event being updated and tracked to represent whether this implementations input is enabled or disabled." +
            "\nDo not assign this if " + nameof(configureManually) + " is checked.")]
        [SerializeField] protected BoolWithEvent inputAllowed = null;


        /// <summary>
        /// Checks if <see cref="inputAllowed"/> will be updated from means outside the script or handled within implementation.
        /// </summary>
        /// <returns>True if <see cref="inputAllowed"/> will be updated from means outside the script or handled within implementation.</returns>
        protected virtual bool ConfiguredManually() => configureManually;


        protected virtual void Awake()
        {
            if (!ConfiguredManually() && inputAllowed == null)
                UnityEngine.Debug.LogError($"ALERT: {gameObject.name}'s Controllable field {nameof(inputAllowed)} is missing!" +
                    $"\nPROPOSAL: Either assign the value or check the {nameof(configureManually)} option.");

            if (ConfiguredManually() && inputAllowed != null)
                UnityEngine.Debug.LogError($"ALERT: {gameObject.name}'s Controllable field {nameof(inputAllowed)} is filled " +
                    $"yet {nameof(configureManually)} has been enabled!" +
                    $"\nPROPOSAL: Either assign the {nameof(inputAllowed)} field to null or uncheck the {nameof(configureManually)} option.");
        }

        protected virtual void OnEnable()
        {
            if (inputAllowed != null)
                inputAllowed.AddListener(OnUpdateInput);
        }

        protected virtual void OnDisable()
        {
            if (inputAllowed != null)
                inputAllowed.RemoveListener(OnUpdateInput);
        }

        /// <summary>
        /// Updates whether this components functionality can be invoked through input.
        /// </summary>
        /// <param name="inputAllowed">Whether this components functionality can be invoked through input.</param>
        protected virtual void OnUpdateInput(bool inputAllowed)
        {
            if (inputAllowed)
                ActivateControls();
            else
                DeactivateControls();
        }

        /// <summary>
        /// Enables whether this components functionality can be invoked through input.
        /// </summary>
        public abstract void ActivateControls();

        /// <summary>
        /// Disables whether this components functionality can be invoked through input.
        /// </summary>
        public abstract void DeactivateControls();


        protected virtual void Start()
        {
#if UNITY_EDITOR
            if (debug)
                ActivateControls();
#endif
        }


        /// <summary>
        /// Evaluates whether this components functionality can be invoked through input.
        /// </summary>
        /// <returns>True if this components functionality can be invoked through input.</returns>
        protected virtual bool InputAllowed() => inputAllowed.Value;

        /// <summary>
        /// Sets the <see cref="inputAllowed"/>'s value to true.
        /// </summary>
        protected virtual void EnableInput() => inputAllowed.SetValue(true);

        /// <summary>
        /// Sets the <see cref="inputAllowed"/>'s value to false.
        /// </summary>
        protected virtual void DisableInput() => inputAllowed.SetValue(false);
    }
}