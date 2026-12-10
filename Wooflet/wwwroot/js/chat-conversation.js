(() => {
  const conversation = document.querySelector(".chat-conversation");
  if (!conversation || typeof signalR === "undefined") return;

  const bookingId = Number(conversation.dataset.bookingId);
  const form = document.getElementById("chat-form");
  const input = document.getElementById("chat-message-input");
  const messages = document.getElementById("chat-messages");
  const status = document.getElementById("chat-status");

  const formatTime = (value) => new Intl.DateTimeFormat(undefined, {
    dateStyle: "short",
    timeStyle: "short"
  }).format(new Date(value));

  const appendMessage = (message) => {
    const item = document.createElement("li");
    item.className = `chat-message ${message.isCurrentUser ? "chat-message-mine" : "chat-message-theirs"}`;

    const sender = document.createElement("span");
    sender.className = "chat-message-sender";
    sender.textContent = message.senderName;

    const body = document.createElement("p");
    body.className = "chat-message-body";
    body.textContent = message.body;

    const time = document.createElement("time");
    time.className = "chat-message-time";
    time.dateTime = message.createdAtUtc;
    time.textContent = formatTime(message.createdAtUtc);

    item.append(sender, body, time);
    messages.append(item);
    item.scrollIntoView({ block: "nearest" });
  };

  const connection = new signalR.HubConnectionBuilder()
    .withUrl("/chatHub")
    .withAutomaticReconnect()
    .build();

  connection.on("ReceiveMessage", async (message) => {
    appendMessage(message);
    try {
      await connection.invoke("MarkRead", bookingId);
    } catch {
      status.textContent = "Message received, but its read status could not be updated.";
    }
  });
  connection.onreconnecting(() => {
    status.textContent = "Connection lost. Reconnecting…";
  });
  connection.onreconnected(async () => {
    try {
      await connection.invoke("JoinBooking", bookingId);
      await connection.invoke("MarkRead", bookingId);
      status.textContent = "Connected.";
    } catch {
      status.textContent = "Unable to reopen this conversation.";
    }
  });
  connection.onclose(() => {
    status.textContent = "Chat disconnected. Refresh the page to reconnect.";
  });

  connection.start()
    .then(() => connection.invoke("JoinBooking", bookingId))
    .then(() => connection.invoke("MarkRead", bookingId))
    .then(() => {
      status.textContent = "";
    })
    .catch(() => {
      status.textContent = "Chat is unavailable. Refresh the page to try again.";
    });

  form.addEventListener("submit", async (event) => {
    event.preventDefault();
    const body = input.value.trim();
    if (!body) {
      input.focus();
      return;
    }

    const sendButton = form.querySelector("button[type=submit]");
    sendButton.disabled = true;
    status.textContent = "Sending…";
    try {
      const message = await connection.invoke("SendMessage", bookingId, body);
      appendMessage(message);
      input.value = "";
      status.textContent = "";
      input.focus();
    } catch {
      status.textContent = "Message not sent. Remove any email address or phone number, then try again.";
    } finally {
      sendButton.disabled = false;
    }
  });
})();
