namespace Wooflet.ViewModels;

public sealed class ChatConversationViewModel
{
    public int BookingId { get; init; }

    public string ParticipantName { get; init; } = string.Empty;

    public IReadOnlyList<ChatMessageViewModel> Messages { get; init; } = [];
}
