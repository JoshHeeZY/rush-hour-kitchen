using UnityEngine;

namespace RushHourKitchen
{
    /// <summary>
    /// Moves the player to the spawn point that matches the role chosen in the main menu.
    /// </summary>
    [DefaultExecutionOrder(ExecutionOrderBeforeDefault)]
    public class PlayerSpawner : MonoBehaviour
    {
        private const int ExecutionOrderBeforeDefault = -100;

        [Tooltip("The player root that holds the CharacterController.")]
        [SerializeField] private Transform player;

        [Header("Spawn Points")]
        [SerializeField] private Transform waiterSpawn;
        [SerializeField] private Transform chefSpawn;
        [SerializeField] private Transform dishwasherSpawn;

        private void Awake()
        {
            SpawnPlayer(GameSession.SelectedRole);
        }

        /// <summary>
        /// Places the player at the spawn point for the given role, facing the spawn point's forward.
        /// </summary>
        public void SpawnPlayer(PlayerRole role)
        {
            Transform spawnPoint = GetSpawnPoint(role);
            if (player == null || spawnPoint == null)
            {
                Debug.LogError($"{nameof(PlayerSpawner)} is missing the player or the {role} spawn point.", this);
                return;
            }

            // A CharacterController overrides direct position changes while enabled.
            CharacterController characterController = player.GetComponent<CharacterController>();
            bool wasControllerEnabled = characterController != null && characterController.enabled;
            if (wasControllerEnabled)
            {
                characterController.enabled = false;
            }

            player.SetPositionAndRotation(spawnPoint.position, Quaternion.Euler(0f, spawnPoint.eulerAngles.y, 0f));

            if (wasControllerEnabled)
            {
                characterController.enabled = true;
            }
        }

        private Transform GetSpawnPoint(PlayerRole role)
        {
            switch (role)
            {
                case PlayerRole.Chef:
                    return chefSpawn;
                case PlayerRole.Dishwasher:
                    return dishwasherSpawn;
                default:
                    return waiterSpawn;
            }
        }
    }
}
