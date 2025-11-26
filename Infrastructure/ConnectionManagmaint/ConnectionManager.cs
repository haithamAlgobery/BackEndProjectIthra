using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.ConnectionManagmaint
{
    public class ConnectionManager :IConnectionManager
    {
        // key = connectionId, value = (userId, connectedAt)
        private static readonly ConcurrentDictionary<string, (string? UserId, DateTime ConnectedAt)> _connections = new();

        public void AddConnection(string connectionId, string? userId)
        {
            _connections[connectionId] = (userId, DateTime.UtcNow);
        }

        public void RemoveConnection(string connectionId)
        {
            _connections.TryRemove(connectionId, out _);
        }

        public IReadOnlyList<string> GetConnections(string userId)
        {
            return _connections
                .Where(c => c.Value.UserId == userId)
                .Select(c => c.Key)
                .ToList();
        }

        public bool IsUserConnected(string userId)
        {
            return _connections.Values.Any(c => c.UserId == userId);
        }

        public int GetUserConnectionCount(string userId)
        {
            return _connections.Values.Count(c => c.UserId == userId);
        }

        public IReadOnlyList<(string ConnectionId, string? UserId, DateTime ConnectedAt)> GetAllConnections()
        {
            return _connections
                .Select(c => (c.Key, c.Value.UserId, c.Value.ConnectedAt))
                .ToList();
        }

        public IReadOnlyList<string?> GetAllConnectedUsers()
        {
            return _connections.Values
                .Select(c => c.UserId)
                .Where(u => u != null)
                .Distinct()
                .ToList();
        }

     
    
    }



}
