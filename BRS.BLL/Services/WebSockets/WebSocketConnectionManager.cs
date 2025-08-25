using System.Net.WebSockets;
using System.Text;

namespace BRS.BLL.Services.WebSockets
{
    public class WebSocketConnectionManager
    {
        private readonly Dictionary<string, WebSocket> _sockets = new();

        public string AddSocket(WebSocket socket)
        {
            var id = Guid.NewGuid().ToString();
            _sockets[id] = socket;
            return id;
        }

        public async Task SendMessageAsync(string message)
        {
            var buffer = Encoding.UTF8.GetBytes(message);
            foreach (var socket in _sockets.Values.Where(s => s.State == WebSocketState.Open))
            {
                await socket.SendAsync(new ArraySegment<byte>(buffer), WebSocketMessageType.Text, true, CancellationToken.None);
            }
        }

        public void RemoveSocket(string id)
        {
            if (_sockets.ContainsKey(id))
                _sockets.Remove(id);
        }
    }
}
