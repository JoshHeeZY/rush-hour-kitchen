using UnityEngine;
using UnityEngine.InputSystem;

namespace RushHourKitchen
{
    /// <summary>
    /// CharacterController-based first-person movement and mouse/gamepad look.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonController : MonoBehaviour
    {
        private const float DefaultMoveSpeed = 4.5f;
        private const float DefaultGravity = -20f;
        private const float DefaultMouseSensitivity = 0.1f;
        private const float DefaultGamepadLookSpeed = 180f;
        private const float DefaultMaxPitch = 85f;
        private const float GroundedStickVelocity = -2f;

        [Header("References")]
        [Tooltip("Child transform that pitches up and down (holds the camera).")]
        [SerializeField] private Transform cameraPivot;

        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private InputActionReference lookAction;

        [Header("Movement")]
        [Tooltip("Walking speed in meters per second.")]
        [SerializeField, Min(0f)] private float moveSpeed = DefaultMoveSpeed;

        [Tooltip("Downward acceleration in meters per second squared (negative).")]
        [SerializeField] private float gravity = DefaultGravity;

        [Header("Look")]
        [Tooltip("Degrees of rotation per pixel of mouse movement.")]
        [SerializeField, Min(0f)] private float mouseSensitivity = DefaultMouseSensitivity;

        [Tooltip("Degrees per second at full gamepad stick deflection.")]
        [SerializeField, Min(0f)] private float gamepadLookSpeed = DefaultGamepadLookSpeed;

        [Tooltip("Maximum up/down look angle in degrees.")]
        [SerializeField, Range(0f, 89f)] private float maxPitch = DefaultMaxPitch;

        private CharacterController characterController;
        private float verticalVelocity;
        private float pitch;

        /// <summary>When false, the player cannot move or look (menus, pause, end of shift).</summary>
        public bool InputEnabled { get; private set; } = true;

        /// <summary>
        /// Enables or disables player control and locks or frees the cursor accordingly.
        /// </summary>
        public void SetInputEnabled(bool isEnabled)
        {
            InputEnabled = isEnabled;
            SetCursorLocked(isEnabled);
        }

        /// <summary>
        /// Locks and hides the cursor for gameplay, or frees it for UI.
        /// </summary>
        public static void SetCursorLocked(bool isLocked)
        {
            Cursor.lockState = isLocked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !isLocked;
        }

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            if (cameraPivot == null)
            {
                Debug.LogError($"{nameof(FirstPersonController)} on {name} has no camera pivot assigned.", this);
            }
        }

        private void OnEnable()
        {
            moveAction?.action.Enable();
            lookAction?.action.Enable();
            SetCursorLocked(InputEnabled);
        }

        private void Update()
        {
            if (InputEnabled)
            {
                UpdateLook();
            }

            UpdateMovement();
        }

        private void UpdateLook()
        {
            if (lookAction == null || cameraPivot == null)
            {
                return;
            }

            InputAction look = lookAction.action;
            Vector2 lookInput = look.ReadValue<Vector2>();
            bool isGamepadLook = look.activeControl?.device is Gamepad;
            Vector2 lookDegrees = isGamepadLook
                ? lookInput * (gamepadLookSpeed * Time.deltaTime)
                : lookInput * mouseSensitivity;

            transform.Rotate(0f, lookDegrees.x, 0f);
            pitch = Mathf.Clamp(pitch - lookDegrees.y, -maxPitch, maxPitch);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        private void UpdateMovement()
        {
            Vector2 moveInput = InputEnabled && moveAction != null
                ? moveAction.action.ReadValue<Vector2>()
                : Vector2.zero;

            Vector3 horizontalVelocity = transform.right * moveInput.x + transform.forward * moveInput.y;
            horizontalVelocity = Vector3.ClampMagnitude(horizontalVelocity, 1f) * moveSpeed;

            if (characterController.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = GroundedStickVelocity;
            }

            verticalVelocity += gravity * Time.deltaTime;

            Vector3 velocity = horizontalVelocity;
            velocity.y = verticalVelocity;
            characterController.Move(velocity * Time.deltaTime);
        }
    }
}
