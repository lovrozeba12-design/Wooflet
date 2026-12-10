namespace Wooflet.ViewModels;

public sealed record ChatMessageViewModel(
    int Id,
    string SenderName,
    string Body,
    DateTimeOffset CreatedAtUtc,
    bool IsCurrentUser);
