using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.ConnectionManagmaint
{
    public interface IConnectionManager
    {
        void AddConnection(string connectionId, string? userId);
        void RemoveConnection(string connectionId);
        IReadOnlyList<string> GetConnections(string userId);
        bool IsUserConnected(string userId);
        int GetUserConnectionCount(string userId);
        IReadOnlyList<(string ConnectionId, string? UserId, DateTime ConnectedAt)> GetAllConnections();
        IReadOnlyList<string?> GetAllConnectedUsers();
       
    }
}
