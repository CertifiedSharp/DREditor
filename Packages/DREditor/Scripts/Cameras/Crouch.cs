//Author: Happy30
//Edited by: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using UnityEngine;
using UnityEngine.InputSystem;

namespace DREditor.Cameras
{
    /// <summary>
    /// Simple System to allow the player to crouch during ThreeD gameplay.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class Crouch : MonoBehaviour
    {
        /// <summary>
        /// The input action (the key press) for performing the crouch behaviour.
        /// </summary>
        [Header("Simple System to allow the player to crouch during ThreeD gameplay.")]
        [Space]
        [Header("Input")]
        [Tooltip("The input action (the key press) for performing the crouch behaviour.")]
        [SerializeField] protected InputActionReference crouch;

        /// <summary>
        /// When true, the player only needs to click the toggle input once between crouching instead of holding the input.
        /// </summary>
        [Header("Settings")]
        [Tooltip("When true, the player only needs to click the toggle input once between crouching instead of holding the input.")]
        [SerializeField] protected bool toggleToCrouch;

        /// <summary>
        /// The height to put the character controller at when crouching.
        /// </summary>
        [Tooltip("The height to put the character controller at when crouching.")]
        [SerializeField] protected float crouchHeight = 0.5f;

        /// <summary>
        /// Omega value for changing the height of the character when crouching over time.
        /// </summary>
        [Tooltip("Omega value for changing the height of the character when crouching over time.")]
        [SerializeField] protected float crouchOmega = 10;

        
        /// <summary>
        /// The character controller to allow the player to crouch.
        /// </summary>
        protected CharacterController characterController;

        /// <summary>
        /// The target height the crouch process should constantly move to when crouching is active.
        /// </summary>
        protected float targetHeight;

        /// <summary>
        /// The initial starting height of the player.
        /// </summary>
        protected float normalHeight;


        protected virtual void Awake() => InitializeControllerHeights();

        /// <summary>
        /// Initializes the CharacterController component and the normal and target heights.
        /// </summary>
        protected virtual void InitializeControllerHeights()
        {
            characterController = GetComponent<CharacterController>();

            normalHeight = characterController.height;

            targetHeight = normalHeight;
        }


        protected virtual void OnEnable()
        {
            crouch.action.started += CrouchCall;

            crouch.action.canceled += UnCrouchCall;
        }

        protected virtual void OnDisable()
        {
            crouch.action.started -= CrouchCall;

            crouch.action.canceled -= UnCrouchCall;
        }

        /// <summary>
        /// Sets the target height to the crouch height depending on whether crouch toggling is on.
        /// </summary>
        /// <param name="context">Unused callback context to fit the input delegate.</param>
        protected virtual void CrouchCall(InputAction.CallbackContext context) =>
            targetHeight = toggleToCrouch ? targetHeight == normalHeight ? crouchHeight : normalHeight : crouchHeight;

        /// <summary>
        /// Sets the target height to the normal height depending on whether crouch toggling is on.
        /// </summary>
        /// <param name="context">Unused callback context to fit the input delegate.</param>
        protected virtual void UnCrouchCall(InputAction.CallbackContext context) => 
            targetHeight = toggleToCrouch ? targetHeight : normalHeight;


        protected virtual void Update() => SetCharacterToCrouchHeight();

        /// <summary>
        /// Sets the height of the character controller down to the target height.
        /// </summary>
        protected virtual void SetCharacterToCrouchHeight() => 
            characterController.height = Mathf.Lerp(characterController.height, targetHeight, crouchOmega * Time.deltaTime);
    }
}