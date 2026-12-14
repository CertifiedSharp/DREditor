//Author: Happy30
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using DREditor.EventObjects;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace DREditor.Cameras
{
    /// <summary>
    /// Moves the character controller when the player inputs to move.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    [ClassHeader("Moves the character controller when the player inputs to move.")]
    public class MovePlayer : MonoBehaviour
    {
        /// <summary>
        /// Global event for whether the player is currently in dialogue gameplay.
        /// </summary>
        [Header("Global Events")]
        [Divider]
        [Tooltip("Global event for whether the player is currently in dialogue gameplay.")]
        [FormerlySerializedAs("InDialogue")]
        [SerializeField] protected BoolWithEvent inDialogue = null;

        /// <summary>
        /// Global event for whether the player is currently running.
        /// </summary>
        [Tooltip("Global event for whether the player is currently running.")]
        [FormerlySerializedAs("Running")]
        [SerializeField] protected BoolWithEvent running;

        /// <summary>
        /// Global event for assigning the players position when entering a room.
        /// </summary>
        [Tooltip("Global event for assigning the players position when entering a room.")]
        [SerializeField] protected TransformWithEvent playerSpawnPoint = null;

        /// <summary>
        /// Global event for the game option where sprinting can be toggled instead of held.
        /// </summary>
        [Tooltip("Global event for the game option where sprinting can be toggled instead of held.")]
        [SerializeField] protected ValueWithEvent<bool, BoolEvent> toggleSprint = null;


        /// <summary>
        /// The input action (the key press) for the player sprinting.
        /// </summary>
        [Header("Input")]
        [Divider]
        [Tooltip("The input action (the key press) for the player sprinting.")]
        [SerializeField] protected InputActionReference sprint;

        /// <summary>
        /// The input action (the key press) for moving the player.
        /// </summary>
        [Tooltip("The input action (the key press) for moving the player.")]
        [SerializeField] protected InputActionReference move;
         

        /// <summary>
        /// How fast the player moves when walking.
        /// </summary>
        [Header("Movement Settings")]
        [Divider]
        [Tooltip("How fast the player moves when walking.")]
        [SerializeField] protected float walkSpeed = 3;

        /// <summary>
        /// How fast the player moves when running.
        /// </summary>
        [Tooltip("How fast the player moves when running.")]
        [SerializeField] protected float runSpeed = 6;

        /// <summary>
        /// How much the player is pulled down when airborne.
        /// </summary>
        [Tooltip("How much the player is pulled down when airborne.")]
        [SerializeField] protected float gravity = 88f;


        /// <summary>
        /// The character controller to move the player.
        /// </summary>
        protected CharacterController characterController;

        /// <summary>
        /// The current rate at which the player can move.
        /// </summary>
        protected float moveSpeed = 0;

        /// <summary>
        /// The final calculated down force to apply the player for the current frame.
        /// </summary>
        protected float downForce;

        /// <summary>
        /// The position of the parent game object or system from this script to account for differences in the parents position.
        /// </summary>
        protected Vector3 initialParentPosition;

        /// <summary>
        /// The calculated amount the character controller should move per frame.
        /// </summary>
        protected Vector3 calculatedMovement;


        protected virtual void Awake()
        {
            characterController = GetComponent<CharacterController>();

            initialParentPosition = transform.parent.position;

            inDialogue.Value = false;
        }

        protected virtual void Start() => CancelSprint(new());

        protected virtual void OnEnable()
        {
            CancelSprint(new());

            SubscribeSprintState(true);

            toggleSprint.AddListener(OnToggleSprintUpdated);
        }

        protected virtual void OnDisable()
        {
            SubscribeSprintState(false);

            toggleSprint.RemoveListener(OnToggleSprintUpdated);
        }

        /// <summary>
        /// Unsubscribes sprint inputs then resubscribes so that the new toggle sprint state will be considered.
        /// </summary>
        /// <param name="toggleSprint">Whether sprinting can be toggled instead of held.</param>
        protected virtual void OnToggleSprintUpdated(bool toggleSprint)
        {
            SubscribeToggleSprint(false);

            SubscribeSprint(false);

            SubscribeSprintState(true);
        }

        /// <summary>
        /// Subscribes or unsubscribes to either the toggle sprint state or the held sprint state.
        /// </summary>
        /// <param name="subscribing">Whether to subscribe to the sprint action or unsubscribe.</param>
        protected virtual void SubscribeSprintState(bool subscribing)
        {
            if (toggleSprint.Value)
                SubscribeToggleSprint(subscribing);
            else
                SubscribeSprint(subscribing);
        }

        /// <summary>
        /// Subscribes or unsubscribes to the held sprint state/mechanic.
        /// </summary>
        /// <param name="subscribing">Whether to subscribe to the sprint action or unsubscribe.</param>
        protected virtual void SubscribeSprint(bool subscribing)
        {
            if (subscribing)
            {
                sprint.action.started += Sprint;

                sprint.action.canceled += CancelSprint;
            }
            else
            {
                sprint.action.started -= Sprint;

                sprint.action.canceled -= CancelSprint;
            }
        }

        /// <summary>
        /// Subscribes or unsubscribes to the toggle sprint state/mechanic.
        /// </summary>
        /// <param name="subscribing">Whether to subscribe to the sprint action or unsubscribe.</param>
        protected virtual void SubscribeToggleSprint(bool subscribing)
        {
            if (subscribing)
                sprint.action.started += ToggleSprint;
            else
                sprint.action.started -= ToggleSprint;
        }

        /// <summary>
        /// Toggles the player speed to the run or walk speed.
        /// </summary>
        /// <param name="context">Unused context to fit the subscription delegate.</param>
        protected virtual void ToggleSprint(InputAction.CallbackContext context) => 
            UpdateMovement(moveSpeed == walkSpeed ? runSpeed : walkSpeed);

        /// <summary>
        /// Updates the player speed to the run speed.
        /// </summary>
        /// <param name="context">Unused context to fit the subscription delegate.</param>
        protected virtual void Sprint(InputAction.CallbackContext context) => 
            UpdateMovement(runSpeed);
        
        /// <summary>
        /// Updates the player speed to the walk speed.
        /// </summary>
        /// <param name="context">Unused context to fit the subscription delegate.</param>
        protected virtual void CancelSprint(InputAction.CallbackContext context) => 
            UpdateMovement(walkSpeed);

        /// <summary>
        /// Updates the player speed to <paramref name="moveSpeed"/>.
        /// </summary>
        /// <param name="moveSpeed">The new rate at which the player can move.</param>
        protected virtual void UpdateMovement(float moveSpeed)
        {
            SetMoveSpeed(moveSpeed);

            UpdateRunningState();
        }

        /// <summary>
        /// Updates the current rate at which the player can move.
        /// </summary>
        /// <param name="moveSpeed">The new rate at which the player can move.</param>
        protected virtual void SetMoveSpeed(float moveSpeed) => this.moveSpeed = moveSpeed;

        /// <summary>
        /// Updates the global event state of whether the player is running.
        /// </summary>
        protected virtual void UpdateRunningState() => running.Value = moveSpeed == runSpeed;


        protected virtual void Update()
        {
            if (CanMovePlayer())
                MoveCharacterController();
        }

        /// <summary>
        /// Evaluates whether the character controller should be moved.
        /// </summary>
        /// <returns></returns>
        protected virtual bool CanMovePlayer() => !inDialogue.Value;

        /// <summary>
        /// Moves the player character controller by a calculated amount.
        /// </summary>
        protected virtual void MoveCharacterController()
        {
            CalculateDownForce();

            CalculateTargetMovement();

            MoveToTargetPosition();
        }

        /// <summary>
        /// Calculates the down force to apply the player for the current frame.
        /// </summary>
        protected virtual void CalculateDownForce() =>
            downForce = !characterController.isGrounded ? downForce - (gravity * Time.deltaTime) : 0;

        /// <summary>
        /// Calculates the amount the character should move on the current frame.
        /// </summary>
        protected virtual void CalculateTargetMovement()
        {
            calculatedMovement = new(move.action.ReadValue<Vector2>().x, 0, move.action.ReadValue<Vector2>().y);

            calculatedMovement = transform.TransformDirection(calculatedMovement);

            calculatedMovement = moveSpeed * Time.deltaTime * calculatedMovement.normalized;

            if (transform.parent.position != initialParentPosition)
            {
                calculatedMovement += transform.parent.position;

                transform.parent.position = initialParentPosition;
            }
        }

        /// <summary>
        /// Moves the character controller to the calculated position.
        /// </summary>
        protected virtual void MoveToTargetPosition() => 
            characterController.Move(new Vector3(calculatedMovement.x, downForce * Time.deltaTime, calculatedMovement.z));


        /// <summary>
        /// Updates the camera position when a scene event for the players position being changed has invoked.
        /// </summary>
        /// <remarks>
        /// Called from Scene Event Listener OnSetPlayerState Scene Event at a priority of 0. <br/>
        /// The reason we do this is because the event will need to be listened to even when this script is DISABLED.
        /// </remarks>
        public virtual void SetPlayerPosition()
        {
            transform.position = playerSpawnPoint.Value.Pos;

            transform.localEulerAngles
                = new Vector2(transform.localEulerAngles.x, playerSpawnPoint.Value.Rot.eulerAngles.y);
        }
    }
}