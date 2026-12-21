using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RushHourKitchen
{
    /// <summary>
    /// Raycasts from the camera to find interactables, shows the prompt, and handles Interact / Drop input.
    /// </summary>
    public class PlayerInteractor : MonoBehaviour
    {
        private const float DefaultInteractRange = 2.5f;
        private const string InteractKeyHint = "[E]";
        private const string DropKeyHint = "[Q] Drop";
        private const string HoldingLabel = "Holding";

        [Header("References")]
        [SerializeField] private Camera viewCamera;
        [SerializeField] private HandSlot hand;
        [SerializeField] private InputActionReference interactAction;
        [SerializeField] private InputActionReference dropAction;

        [Tooltip("Optional on-screen label for the current prompt.")]
        [SerializeField] private TMP_Text promptLabel;

        [Header("Detection")]
        [Tooltip("Maximum distance in meters the player can interact from.")]
        [SerializeField, Min(0.1f)] private float interactRange = DefaultInteractRange;

        [Tooltip("Layers that can block or receive the interaction ray.")]
        [SerializeField] private LayerMask interactionMask = Physics.DefaultRaycastLayers;

        /// <summary>The interactable currently under the crosshair, or null.</summary>
        public IInteractable CurrentTarget { get; private set; }

        /// <summary>The full prompt text currently shown to the player (empty when nothing to show).</summary>
        public string CurrentPrompt { get; private set; } = string.Empty;

        private void OnEnable()
        {
            if (interactAction != null)
            {
                interactAction.action.Enable();
                interactAction.action.performed += OnInteractPerformed;
            }

            if (dropAction != null)
            {
                dropAction.action.Enable();
                dropAction.action.performed += OnDropPerformed;
            }
        }

        private void OnDisable()
        {
            if (interactAction != null)
            {
                interactAction.action.performed -= OnInteractPerformed;
            }

            if (dropAction != null)
            {
                dropAction.action.performed -= OnDropPerformed;
            }

            CurrentTarget = null;
            SetPrompt(string.Empty);
        }

        private void Update()
        {
            CurrentTarget = FindTarget();
            SetPrompt(BuildPrompt());
        }

        private IInteractable FindTarget()
        {
            if (viewCamera == null)
            {
                return null;
            }

            Transform cameraTransform = viewCamera.transform;
            if (!Physics.Raycast(cameraTransform.position, cameraTransform.forward, out RaycastHit hit, interactRange, interactionMask, QueryTriggerInteraction.Collide))
            {
                return null;
            }

            return hit.collider.GetComponentInParent<IInteractable>();
        }

        private string BuildPrompt()
        {
            if (CurrentTarget != null && CurrentTarget.CanInteract(hand))
            {
                return $"{InteractKeyHint} {CurrentTarget.GetPrompt(hand)}";
            }

            if (hand != null && !hand.IsEmpty)
            {
                return $"{HoldingLabel} {hand.HeldItem.DisplayName}   {DropKeyHint}";
            }

            return string.Empty;
        }

        private void SetPrompt(string prompt)
        {
            CurrentPrompt = prompt;
            if (promptLabel != null)
            {
                promptLabel.text = prompt;
            }
        }

        private void OnInteractPerformed(InputAction.CallbackContext context)
        {
            if (CurrentTarget != null && CurrentTarget.CanInteract(hand))
            {
                CurrentTarget.Interact(hand);
            }
        }

        private void OnDropPerformed(InputAction.CallbackContext context)
        {
            if (hand != null && !hand.IsEmpty)
            {
                hand.Drop();
            }
        }
    }
}
