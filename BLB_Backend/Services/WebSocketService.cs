using System.Text;
using System.Text.Json;
using System.Net.WebSockets;
using System.Net;


namespace BLB_Backend.Services
{
    public class WebSocketService
    {
        private WebSocket? currentSocket;
        private readonly object socketLock = new object();

        public async Task AcceptClient(HttpListenerContext context)
        {
            if (!context.Request.IsWebSocketRequest)
            {
                context.Response.StatusCode = 400;
                context.Response.Close();
                return;
            }

            var wsContext = await context.AcceptWebSocketAsync(null);
            var socket = wsContext.WebSocket;

            lock (socketLock)
                currentSocket = socket;

            // Send initial connected message
            Console.WriteLine("Frontend connected");
            await SafeSend(socket, new { status = "connected" });

            // Monitor for disconnect
            _ = Task.Run(async () =>
            {
                var buffer = new byte[1];
                try
                {
                    while (socket.State == WebSocketState.Open)
                    {
                        var result = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
                        if (result.MessageType == WebSocketMessageType.Close)
                            break;
                    }
                }
                catch { }
                finally
                {
                    Console.WriteLine("Frontend disconnected");
                    lock (socketLock) { if (currentSocket == socket) currentSocket = null; }
                }
            });
        }

        public async Task Send(object payload)
        {
            WebSocket? socketCopy;
            lock (socketLock)
                socketCopy = currentSocket;

            if (socketCopy == null || socketCopy.State != WebSocketState.Open)
                return;

            await SafeSend(socketCopy, payload);
        }

        private static async Task SafeSend(WebSocket socket, object payload)
        {
            var json = JsonSerializer.Serialize(payload);
            var bytes = Encoding.UTF8.GetBytes(json);
            try
            {
                await socket.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, CancellationToken.None);
            }
            catch { }
        }
    }
}