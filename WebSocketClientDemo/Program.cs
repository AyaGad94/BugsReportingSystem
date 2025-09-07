using System;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        using var client = new ClientWebSocket();
        var uri = new Uri("ws://bds44.runasp.net/ws");

        Console.WriteLine("Connecting to WebSocket...");
        await client.ConnectAsync(uri, CancellationToken.None);
        Console.WriteLine("Connected!");

        // Send a message
        string message = "Hello from C# client";
        var bytesToSend = Encoding.UTF8.GetBytes(message);
        await client.SendAsync(new ArraySegment<byte>(bytesToSend), WebSocketMessageType.Text, true, CancellationToken.None);
        Console.WriteLine($"Sent: {message}");

        // Receive a message
        var buffer = new byte[1024];

        while (client.State == WebSocketState.Open)
        {
            var result = await client.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
            var receivedMessage = Encoding.UTF8.GetString(buffer, 0, result.Count);
            Console.WriteLine($"📨 Notification received: {receivedMessage}");
        }


        // Close connection
        await client.CloseAsync(WebSocketCloseStatus.NormalClosure, "Done", CancellationToken.None);
        Console.WriteLine("Connection closed.");
    }
}
