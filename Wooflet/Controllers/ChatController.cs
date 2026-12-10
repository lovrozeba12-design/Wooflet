using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Wooflet.Data;
using Wooflet.Hubs;
using Wooflet.Services;
using Wooflet.ViewModels;

namespace Wooflet.Controllers;

[Authorize]
public sealed class ChatController(
    ApplicationDbContext dbContext,
    IHubContext<ChatHub> hubContext) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
        {
            return Challenge();
        }

        var conversationRows = await dbContext.Bookings
            .AsNoTracking()
            .Where(booking => booking.OwnerId == userId || booking.WalkerProfileId == userId)
            .Select(booking => new
            {
                BookingId = booking.Id,
                IsCurrentUserOwner = booking.OwnerId == userId,
                ParticipantFullName = booking.OwnerId == userId
                    ? booking.WalkerProfile.ApplicationUser.FullName
                    : booking.Owner.FullName,
                UnreadCount = booking.ChatMessages.Count(message =>
                    message.SenderId != userId && message.ReadAtUtc == null),
                LatestMessagePreview = booking.ChatMessages
                    .OrderByDescending(message => message.CreatedAtUtc)
                    .ThenByDescending(message => message.Id)
                    .Select(message => message.Body)
                    .FirstOrDefault(),
                LatestMessageAtUtc = booking.ChatMessages
                    .OrderByDescending(message => message.CreatedAtUtc)
                    .ThenByDescending(message => message.Id)
                    .Select(message => (DateTimeOffset?)message.CreatedAtUtc)
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        var conversations = conversationRows
            .Select(conversation => new ChatInboxItemViewModel
            {
                BookingId = conversation.BookingId,
                ParticipantName = ChatTextPolicy.SafeDisplayName(
                    conversation.ParticipantFullName,
                    conversation.IsCurrentUserOwner ? "Walker" : "Owner"),
                UnreadCount = conversation.UnreadCount,
                LatestMessagePreview = conversation.LatestMessagePreview,
                LatestMessageAtUtc = conversation.LatestMessageAtUtc
            })
            .OrderByDescending(conversation => conversation.LatestMessageAtUtc)
            .ThenBy(conversation => conversation.BookingId)
            .ToList();
        return View(conversations);
    }

    public async Task<IActionResult> Conversation(int id, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
        {
            return Challenge();
        }

        var booking = await dbContext.Bookings
            .AsNoTracking()
            .Where(candidate => candidate.Id == id &&
                (candidate.OwnerId == userId || candidate.WalkerProfileId == userId))
            .Select(candidate => new
            {
                candidate.Id,
                candidate.OwnerId,
                candidate.WalkerProfileId,
                IsCurrentUserOwner = candidate.OwnerId == userId,
                ParticipantFullName = candidate.OwnerId == userId
                    ? candidate.WalkerProfile.ApplicationUser.FullName
                    : candidate.Owner.FullName
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (booking is null)
        {
            return NotFound();
        }

        var readAtUtc = DateTimeOffset.UtcNow;
        await dbContext.ChatMessages
            .Where(message => message.BookingId == id &&
                message.SenderId != userId &&
                message.ReadAtUtc == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(message => message.ReadAtUtc, readAtUtc),
                cancellationToken);

        var unreadCount = await dbContext.ChatMessages
            .CountAsync(message => message.BookingId == id &&
                message.SenderId != userId &&
                message.ReadAtUtc == null,
                cancellationToken);
        await hubContext.Clients.User(userId)
            .SendAsync("UnreadCountChanged", id, unreadCount, cancellationToken);

        var messageRows = await dbContext.ChatMessages
            .AsNoTracking()
            .Where(message => message.BookingId == id)
            .OrderBy(message => message.CreatedAtUtc)
            .ThenBy(message => message.Id)
            .Select(message => new
            {
                message.Id,
                message.SenderId,
                SenderFullName = message.Sender.FullName,
                message.Body,
                message.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);

        var messages = messageRows
            .Select(message => new ChatMessageViewModel(
                message.Id,
                ChatTextPolicy.SafeDisplayName(
                    message.SenderFullName,
                    message.SenderId == booking.OwnerId ? "Owner" : "Walker"),
                message.Body,
                message.CreatedAtUtc,
                message.SenderId == userId))
            .ToList();

        var model = new ChatConversationViewModel
        {
            BookingId = booking.Id,
            ParticipantName = ChatTextPolicy.SafeDisplayName(
                booking.ParticipantFullName,
                booking.IsCurrentUserOwner ? "Walker" : "Owner"),
            Messages = messages
        };
        return View(model);
    }
}
