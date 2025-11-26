using Infrastructure.ConnectionManagmaint;
using Infrastructure.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApiProject.Controllers
{
    [Route("api/connection")]
    [ApiController]
    public class ConnectionController : ControllerBase
    {
        private readonly IConnectionManager _connectionManager;

        public ConnectionController(IConnectionManager connectionManager)
        {
            _connectionManager = connectionManager;
        }


        [HttpGet("users")]
       [Authorize(Roles = $"{RoleName.Admin}")]
        public IActionResult GetAllConnectedUsers()
        {
            var users = _connectionManager.GetAllConnectedUsers();
            return Ok(users);
        }


        [HttpGet("connections")]
       [Authorize(Roles = $"{RoleName.Admin}")]
        public IActionResult GetAllConnections()
        {
            var connections = _connectionManager.GetAllConnections();
            return Ok(connections);
        }


        [HttpGet("user/{userId}/count")]
      [Authorize(Roles = $"{RoleName.Admin}")]
        public IActionResult GetUserConnectionCount(string userId)
        {
            var count = _connectionManager.GetUserConnectionCount(userId);
            return Ok(new { UserId = userId, ConnectionCount = count });
        }


        [HttpGet("user/{userId}/connections")]
       [Authorize(Roles = $"{RoleName.Admin}")]
        public IActionResult GetUserConnections(string userId)
        {
            var connections = _connectionManager.GetConnections(userId);
            return Ok(connections);
        }

        [HttpGet("user/{userId}/isUserConnected")]
        [Authorize(Roles = $"{RoleName.Admin}")]
        public IActionResult IsUserConnected(string userId)
        {
            return Ok(_connectionManager.IsUserConnected(userId));
        }


    }
}
