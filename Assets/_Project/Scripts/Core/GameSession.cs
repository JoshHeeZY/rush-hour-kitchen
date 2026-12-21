using UnityEngine;

namespace RushHourKitchen
{
    /// <summary>
    /// Holds session state that must survive scene loads, such as the selected role.
    /// </summary>
    public static class GameSession
    {
        private const PlayerRole DefaultRole = PlayerRole.Waiter;

        /// <summary>The role the player chose for the current shift.</summary>
        public static PlayerRole SelectedRole { get; private set; } = DefaultRole;

        /// <summary>True once the player has picked a role from the menu.</summary>
        public static bool HasSelectedRole { get; private set; }

        /// <summary>
        /// Stores the role the player will play in the next shift.
        /// </summary>
        public static void SelectRole(PlayerRole role)
        {
            SelectedRole = role;
            HasSelectedRole = true;
        }

        /// <summary>
        /// Clears session state back to defaults.
        /// </summary>
        public static void Reset()
        {
            SelectedRole = DefaultRole;
            HasSelectedRole = false;
        }

        // Keeps static state clean when Enter Play Mode Options skip the domain reload.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlayModeEnter()
        {
            Reset();
        }
    }
}
