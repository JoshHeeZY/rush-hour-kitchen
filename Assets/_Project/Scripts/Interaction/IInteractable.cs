namespace RushHourKitchen
{
    /// <summary>
    /// Anything the player can aim at and use with the Interact action.
    /// </summary>
    public interface IInteractable
    {
        /// <summary>
        /// Short action text shown on screen, e.g. "Pick up Plate". The key hint is added by the interactor.
        /// </summary>
        string GetPrompt(HandSlot hand);

        /// <summary>
        /// Whether the interaction is currently possible given what the player is holding.
        /// </summary>
        bool CanInteract(HandSlot hand);

        /// <summary>
        /// Performs the interaction.
        /// </summary>
        void Interact(HandSlot hand);
    }
}
