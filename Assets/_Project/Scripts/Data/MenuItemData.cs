using UnityEngine;

namespace RushHourKitchen
{
    /// <summary>
    /// Defines a single dish or drink on the restaurant menu.
    /// </summary>
    [CreateAssetMenu(fileName = "MenuItem", menuName = "Rush Hour Kitchen/Menu Item")]
    public class MenuItemData : ScriptableObject
    {
        private const float DefaultPriceRinggit = 5f;
        private const float DefaultPrepTimeSeconds = 8f;
        private const float MinimumPrepTimeSeconds = 0.5f;

        [Header("Display")]
        [Tooltip("Name shown on order tickets and the HUD.")]
        [SerializeField] private string displayName = "New Dish";

        [Header("Economy")]
        [Tooltip("Price charged to the customer, in Malaysian Ringgit (RM).")]
        [SerializeField, Min(0f)] private float priceRinggit = DefaultPriceRinggit;

        [Header("Kitchen")]
        [Tooltip("Seconds of cooking required at the station before the dish is ready.")]
        [SerializeField, Min(MinimumPrepTimeSeconds)] private float prepTimeSeconds = DefaultPrepTimeSeconds;

        [Tooltip("Station the chef must use to prepare this item.")]
        [SerializeField] private StationType requiredStation = StationType.Rice;

        [Tooltip("Prefab spawned on the plate once the dish is cooked.")]
        [SerializeField] private GameObject dishPrefab;

        /// <summary>Name shown on order tickets and the HUD.</summary>
        public string DisplayName => displayName;

        /// <summary>Price charged to the customer, in RM.</summary>
        public float PriceRinggit => priceRinggit;

        /// <summary>Seconds of cooking required before the dish is ready.</summary>
        public float PrepTimeSeconds => prepTimeSeconds;

        /// <summary>Station the chef must use to prepare this item.</summary>
        public StationType RequiredStation => requiredStation;

        /// <summary>Prefab spawned on the plate once the dish is cooked. May be null in greybox.</summary>
        public GameObject DishPrefab => dishPrefab;
    }
}
