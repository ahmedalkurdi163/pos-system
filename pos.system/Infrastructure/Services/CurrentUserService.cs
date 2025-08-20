using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor; // Used to access the current HTTP context

        // Constructor that initializes the IHttpContextAccessor dependency
        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        // Method to retrieve the current user's ID
        public string? GetUserId()
        {
            // Attempt to get the user ID from the current HTTP context's claims
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return userId; // Returns the user ID or null if not found
        }
    }

}
