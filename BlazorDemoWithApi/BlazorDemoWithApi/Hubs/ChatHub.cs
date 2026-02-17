using BlazorDemoWithApi;
using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;
using System.Threading.Tasks;

public class ChatHub : Hub
{
    private static readonly ConcurrentDictionary<string, string> UserConnections = new();

    public override async Task OnConnectedAsync()
    {
        var httpContext = Context.GetHttpContext();
        var userId = Context.GetHttpContext()?.Request.Query["userId"].ToString();

        if (!string.IsNullOrEmpty(userId))
        {
            UserConnections[Context.ConnectionId] = userId;
            await Groups.AddToGroupAsync(Context.ConnectionId, userId);
        }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception exception)
    {
        if (UserConnections.TryRemove(Context.ConnectionId, out var userId))
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, userId);
        }

        await base.OnDisconnectedAsync(exception);
    }

    // ✅ Updated SendPrivateMessage with senderId
    public async Task SendPrivateMessage(string toUserId, string message, int senderId)
    {
        var chatMsg = new ChatMessages
        {
            SenderId = senderId,
            Message = message
        };

        await Clients.Group(toUserId).SendAsync("ReceiveMessage", chatMsg);
    }
}

//using Microsoft.AspNetCore.SignalR;
//public class ChatHub : Hub
//{
//    public override async Task OnConnectedAsync()
//    {
//        var httpContext = Context.GetHttpContext();
//        var userId = Context.GetHttpContext()?.Request.Query["userId"].ToString();

//        if (!string.IsNullOrEmpty(userId))
//        {
//            // Add this connection to a group named by userId
//            await Groups.AddToGroupAsync(Context.ConnectionId, userId);
//        }

//        await base.OnConnectedAsync();
//    }

//    // Send a private message to a specific user, including senderId
//    public async Task SendPrivateMessage(string toUserId, string message, string senderId)
//    {
//        // Format message with sender info
//        string formattedMessage = $"User {senderId}: {message}";

//        // Send only to the target user's group
//        await Clients.Group(toUserId).SendAsync("ReceiveMessage", formattedMessage);
//    }
//}

//namespace BlazorDemoWithApi.Hubs
//{
//    public class ChatHub:Hub
//    {
//        public override async Task OnConnectedAsync()
//        {
//            var userId = Context.GetHttpContext()?.Request.Query["userId"].ToString();

//            if (!string.IsNullOrEmpty(userId))
//            {
//                await Groups.AddToGroupAsync(Context.ConnectionId, userId);
//            }

//            await base.OnConnectedAsync();
//        }

//        // Send message privately to selected user
//        public async Task SendPrivateMessage(string toUserId, string message)
//        {
//            await Clients.Group(toUserId.ToString()).SendAsync("ReceiveMessage", message);
//        }
//    }
//}
