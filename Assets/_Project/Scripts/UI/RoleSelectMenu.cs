using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RushHourKitchen
{
    /// <summary>
    /// Main menu controller: the player picks a role card, then starts the shift.
    /// </summary>
    public class RoleSelectMenu : MonoBehaviour
    {
        private const string DefaultGameplaySceneName = "Restaurant";
        private const string NoRoleSelectedText = "Pick a role to start your shift";
        private const string SelectedRolePrefix = "Today you are the";

        [Serializable]
        private class RoleOption
        {
            public PlayerRole role;
            public Button button;
        }

        [Header("References")]
        [SerializeField] private RoleOption[] roleOptions = Array.Empty<RoleOption>();
        [SerializeField] private Button startButton;
        [SerializeField] private TMP_Text selectedRoleLabel;

        [Header("Settings")]
        [Tooltip("Scene loaded when the shift starts. Must be in the build scene list.")]
        [SerializeField] private string gameplaySceneName = DefaultGameplaySceneName;

        [SerializeField] private Color selectedCardColor = new Color(1f, 0.78f, 0.25f, 1f);
        [SerializeField] private Color unselectedCardColor = Color.white;

        private PlayerRole? pendingRole;

        private void Awake()
        {
            foreach (RoleOption option in roleOptions)
            {
                if (option.button == null)
                {
                    continue;
                }

                PlayerRole optionRole = option.role;
                option.button.onClick.AddListener(() => SelectRole(optionRole));
            }

            if (startButton != null)
            {
                startButton.onClick.AddListener(StartShift);
            }

            RefreshVisuals();
        }

        private void Start()
        {
            FirstPersonController.SetCursorLocked(false);
        }

        /// <summary>
        /// Marks a role as the pending choice and highlights its card.
        /// </summary>
        public void SelectRole(PlayerRole role)
        {
            pendingRole = role;
            RefreshVisuals();
        }

        /// <summary>
        /// Stores the chosen role in the session and loads the gameplay scene.
        /// </summary>
        public void StartShift()
        {
            if (!pendingRole.HasValue)
            {
                return;
            }

            GameSession.SelectRole(pendingRole.Value);
            SceneManager.LoadScene(gameplaySceneName);
        }

        private void RefreshVisuals()
        {
            foreach (RoleOption option in roleOptions)
            {
                if (option.button == null || option.button.image == null)
                {
                    continue;
                }

                bool isSelected = pendingRole.HasValue && pendingRole.Value == option.role;
                option.button.image.color = isSelected ? selectedCardColor : unselectedCardColor;
            }

            if (startButton != null)
            {
                startButton.interactable = pendingRole.HasValue;
            }

            if (selectedRoleLabel != null)
            {
                selectedRoleLabel.text = pendingRole.HasValue
                    ? $"{SelectedRolePrefix} {pendingRole.Value}"
                    : NoRoleSelectedText;
            }
        }
    }
}
