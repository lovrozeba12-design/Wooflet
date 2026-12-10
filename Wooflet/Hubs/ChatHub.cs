using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Wooflet.Data;
using Wooflet.Models;
using Wooflet.Services;
using Wooflet.ViewModels;

namespace Wooflet.Hubs;

[Authorize]
public sealed class ChatHub(ApplicationDbContext dbContext) : Hub
{
    private const int MaximumMessageLength = 2000;

    public async Task JoinBooking(int bookingId)
    {
        var (booking, _) = await GetAuthorizedBookingAsync(bookingId);
        await Groups.AddToGroupAsync(Context.ConnectionId, BookingGroup(booking));
    }

    public async Task<ChatMessageViewModel> SendMessage(int bookingId, string? body)
    {
        var (booking, senderId) = await GetAuthorizedBookingAsync(bookingId);
        var normalizedBody = body?.Trim();
        if (string.IsNullOrWhiteSpace(normalizedBody) ||
            normalizedBody.Length > MaximumMessageLength ||
            ChatTextPolicy.ContainsContactInformation(normalizedBody))
        {
            throw new HubException("Enter a message without contact details (up to 2000 characters).");
        }

        var sender = await dbContext.Users
            .Where(user => user.Id == senderId)
            .Select(user => new { user.FullName })
            .SingleOrDefaultAsync(Context.ConnectionAborted);
        if (sender is null)
        {
            throw new HubException("Message could not be sent.");
        }

        var message = new ChatMessage
        {
            BookingId = booking.Id,
            SenderId = senderId,
            Body = normalizedBody,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };
        dbContext.ChatMessages.Add(message);
        await dbContext.SaveChangesAsync(Context.ConnectionAborted);

        var senderName = ChatTextPolicy.SafeDisplayName(
            sender.FullName,
            booking.OwnerId == senderId ? "Owner" : "Walker");
        var viewModel = new ChatMessageViewModel(
            message.Id,
            senderName,
            message.Body,
            message.CreatedAtUtc,
            true);

        await Clients.OthersInGroup(BookingGroup(booking))
            .SendAsync("ReceiveMessage", viewModel with { IsCurrentUser = false }, Context.ConnectionAborted);

        var recipientId = booking.OwnerId == senderId ? booking.WalkerProfileId : booking.OwnerId;
        var recipientUnreadCount = await dbContext.ChatMessages
            .CountAsync(candidate => candidate.BookingId == booking.Id &&
                candidate.SenderId != recipientId &&
                candidate.ReadAtUtc == null,
                Context.ConnectionAborted);
        await Clients.User(recipientId)
            .SendAsync("UnreadCountChanged", booking.Id, recipientUnreadCount, Context.ConnectionAborted);

        var inboxUpdate = new
        {
            booking.Id,
            SenderName = senderName,
            message.Body,
            message.CreatedAtUtc
        };
        await Clients.User(senderId)
            .SendAsync("InboxMessageChanged", inboxUpdate, Context.ConnectionAborted);
        await Clients.User(recipientId)
            .SendAsync("InboxMessageChanged", inboxUpdate, Context.ConnectionAborted);

        return viewModel;
    }

    public async Task MarkRead(int bookingId)
    {
        var (booking, userId) = await GetAuthorizedBookingAsync(bookingId);
        await dbContext.ChatMessages
            .Where(message => message.BookingId == booking.Id &&
                message.SenderId != userId &&
                message.ReadAtUtc == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(message => message.ReadAtUtc, DateTimeOffset.UtcNow),
                Context.ConnectionAborted);

        var unreadCount = await dbContext.ChatMessages
            .CountAsync(message => message.BookingId == booking.Id &&
                message.SenderId != userId &&
                message.ReadAtUtc == null,
                Context.ConnectionAborted);
        await Clients.User(userId)
            .SendAsync("UnreadCountChanged", booking.Id, unreadCount, Context.ConnectionAborted);
    }

    private async Task<(Booking Booking, string UserId)> GetAuthorizedBookingAsync(int bookingId)
    {
        var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            throw new HubException("Booking unavailable.");
        }

        var booking = await dbContext.Bookings
            .AsNoTracking()
            .SingleOrDefaultAsync(candidate =>
                candidate.Id == bookingId &&
                (candidate.OwnerId == userId || candidate.WalkerProfileId == userId),
                Context.ConnectionAborted);
        if (booking is null)
        {
            throw new HubException("Booking unavailable.");
        }

        return (booking, userId);
    }

    private static string BookingGroup(Booking booking)
    {
        var participants = $"{booking.OwnerId.Length}:{booking.OwnerId}{booking.WalkerProfileId.Length}:{booking.WalkerProfileId}";
        var fingerprint = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(participants)));
        return $"booking:{booking.Id}:{fingerprint}";
    }

}
