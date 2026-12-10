(() => {
  const inbox = document.getElementById("chat-inbox");
  if (!inbox || typeof signalR === "undefined") return;

  const status = document.getElementById("inbox-status");
  const formatTime = (value) => new Intl.DateTimeFormat(undefined, {
    dateStyle: "short",
    timeStyle: "short"
  }).format(new Date(value));

  const findConversation = (bookingId) =>
    inbox.querySelector(`[data-booking-id="${Number(bookingId)}"]`);

  const connection = new signalR.HubConnectionBuilder()
    .withUrl("/chatHub")
    .withAutomaticReconnect()
    .build();

  connection.on("UnreadCountChanged", (bookingId, unreadCount) => {
    const item = findConversation(bookingId);
    const badge = item?.querySelector("[data-unread-count]");
    if (!badge) return;

    badge.textContent = String(unreadCount);
    badge.hidden = unreadCount === 0;
    badge.setAttribute("aria-label", `${unreadCount} unread messages`);
  });

  connection.on("InboxMessageChanged", (update) => {
    const item = findConversation(update.id);
    if (!item) return;

    const preview = item.querySelector("[data-latest-preview]");
    const time = item.querySelector("[data-latest-at]");
    if (preview) preview.textContent = update.body;
    if (time) {
      time.dateTime = update.createdAtUtc;
      time.textContent = formatTime(update.createdAtUtc);
    }
    inbox.prepend(item);
    status.textContent = `New message from ${update.senderName}.`;
  });

  connection.start().catch(() => {
    status.textContent = "Live updates are unavailable. Reload to try again.";
  });
})();
