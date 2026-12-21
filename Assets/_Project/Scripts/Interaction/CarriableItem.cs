using UnityEngine;

namespace RushHourKitchen
{
    /// <summary>
    /// An object the player can pick up and carry in their hand (plates, dishes, order tickets).
    /// </summary>
    [DisallowMultipleComponent]
    public class CarriableItem : MonoBehaviour, IInteractable
    {
        private const string PickUpVerb = "Pick up";

        [Tooltip("Name shown in prompts and on the HUD.")]
        [SerializeField] private string displayName = "Item";

        private Rigidbody body;
        private Collider[] itemColliders;

        /// <summary>Name shown in prompts and on the HUD.</summary>
        public string DisplayName => displayName;

        /// <summary>True while the item is in the player's hand.</summary>
        public bool IsHeld { get; private set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            itemColliders = GetComponentsInChildren<Collider>();
        }

        /// <inheritdoc />
        public string GetPrompt(HandSlot hand)
        {
            return $"{PickUpVerb} {displayName}";
        }

        /// <inheritdoc />
        public bool CanInteract(HandSlot hand)
        {
            return !IsHeld && hand != null && hand.IsEmpty;
        }

        /// <inheritdoc />
        public void Interact(HandSlot hand)
        {
            hand.TryHold(this);
        }

        /// <summary>
        /// Attaches the item to a hand anchor and disables its physics.
        /// </summary>
        public void AttachToHand(Transform handAnchor)
        {
            IsHeld = true;
            SetPhysicsActive(false);
            SetCollidersEnabled(false);
            transform.SetParent(handAnchor, false);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
        }

        /// <summary>
        /// Releases the item into the world at the given pose with physics enabled.
        /// </summary>
        public void DropAt(Vector3 position, Quaternion rotation)
        {
            IsHeld = false;
            transform.SetParent(null, true);
            transform.SetPositionAndRotation(position, rotation);
            SetCollidersEnabled(true);
            SetPhysicsActive(true);
        }

        /// <summary>
        /// Snaps the item onto a fixed point (counter, rack, station) with physics disabled.
        /// </summary>
        public void PlaceAt(Transform placementPoint)
        {
            IsHeld = false;
            SetPhysicsActive(false);
            transform.SetParent(placementPoint, false);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            SetCollidersEnabled(true);
        }

        private void SetPhysicsActive(bool isActive)
        {
            if (body == null)
            {
                return;
            }

            body.isKinematic = !isActive;
            if (isActive)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }
        }

        private void SetCollidersEnabled(bool isEnabled)
        {
            foreach (Collider itemCollider in itemColliders)
            {
                itemCollider.enabled = isEnabled;
            }
        }
    }
}
