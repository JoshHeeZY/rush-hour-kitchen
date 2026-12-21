using System;
using UnityEngine;

namespace RushHourKitchen
{
    /// <summary>
    /// Holds the single item the player is carrying, parented to an anchor in front of the camera.
    /// </summary>
    public class HandSlot : MonoBehaviour
    {
        private const float DefaultDropDistance = 1f;
        private const float WallClearance = 0.2f;

        [Tooltip("Transform in front of the camera where held items are parented.")]
        [SerializeField] private Transform handAnchor;

        [Tooltip("Origin and direction used when dropping an item (usually the camera).")]
        [SerializeField] private Transform dropOrigin;

        [Tooltip("How far in front of the player a dropped item appears.")]
        [SerializeField, Min(0.1f)] private float dropDistance = DefaultDropDistance;

        /// <summary>The item currently held, or null.</summary>
        public CarriableItem HeldItem { get; private set; }

        /// <summary>True when the player is not carrying anything.</summary>
        public bool IsEmpty => HeldItem == null;

        /// <summary>Raised whenever the held item changes. The argument is the new item, or null.</summary>
        public event Action<CarriableItem> HeldItemChanged;

        /// <summary>
        /// Puts an item in the hand if the hand is empty.
        /// </summary>
        /// <returns>True if the item is now held.</returns>
        public bool TryHold(CarriableItem item)
        {
            if (item == null || !IsEmpty)
            {
                return false;
            }

            HeldItem = item;
            item.AttachToHand(handAnchor);
            HeldItemChanged?.Invoke(HeldItem);
            return true;
        }

        /// <summary>
        /// Removes the item from the hand without placing it. The caller is responsible for positioning it.
        /// </summary>
        /// <returns>The released item, or null if the hand was empty.</returns>
        public CarriableItem Release()
        {
            CarriableItem releasedItem = HeldItem;
            if (releasedItem == null)
            {
                return null;
            }

            HeldItem = null;
            HeldItemChanged?.Invoke(null);
            return releasedItem;
        }

        /// <summary>
        /// Drops the held item into the world in front of the player.
        /// </summary>
        public void Drop()
        {
            CarriableItem releasedItem = Release();
            if (releasedItem == null)
            {
                return;
            }

            Transform origin = dropOrigin != null ? dropOrigin : transform;
            Vector3 dropDirection = origin.forward;
            float distance = dropDistance;
            if (Physics.Raycast(origin.position, dropDirection, out RaycastHit hit, dropDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                distance = Mathf.Max(0f, hit.distance - WallClearance);
            }

            Vector3 flatForward = Vector3.ProjectOnPlane(dropDirection, Vector3.up);
            Quaternion dropRotation = flatForward.sqrMagnitude > 0f ? Quaternion.LookRotation(flatForward) : Quaternion.identity;
            releasedItem.DropAt(origin.position + dropDirection * distance, dropRotation);
        }
    }
}
