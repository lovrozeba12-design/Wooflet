namespace Wooflet.ViewModels;

public sealed class ChatInboxItemViewModel
{
    public int BookingId { get; init; }

    public string ParticipantName { get; init; } = string.Empty;

    public int UnreadCount { get; init; }

    public string? LatestMessagePreview { get; init; }

    public DateTimeOffset? LatestMessageAtUtc { get; init; }
}
