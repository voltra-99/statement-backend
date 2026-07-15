using System;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using StatementIQ.Application.Common.Interfaces;

namespace StatementIQ.API.Services
{
    /// <summary>
    /// Service to retrieve the current user's security context using HttpContext.
    /// </summary>
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private static Guid? _fallbackUserId;
        private static string? _fallbackUsername;

        /// <summary>
        /// Initializes a new instance of the <see cref="CurrentUserService"/> class.
        /// </summary>
        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        /// <inheritdoc />
        public Guid? UserId
        {
            get
            {
                var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
                if (Guid.TryParse(userIdClaim, out var guid))
                {
                    return guid;
                }

                if (_fallbackUserId.HasValue)
                {
                    return _fallbackUserId.Value;
                }

                // Fallback for Development/testing when not authorized/authenticated
                var httpContext = _httpContextAccessor.HttpContext;
                if (httpContext != null)
                {
                    try
                    {
                        var db = httpContext.RequestServices.GetService(typeof(IApplicationDbContext)) as IApplicationDbContext;
                        if (db != null)
                        {
                            var firstUser = db.Users.Select(u => u.Id).FirstOrDefault();
                            if (firstUser != Guid.Empty)
                            {
                                _fallbackUserId = firstUser;
                                return firstUser;
                            }
                        }
                    }
                    catch
                    {
                        // Safely suppress database concurrency / busy context exceptions during SaveChangesAsync
                    }
                }
                return null;
            }
        }

        /// <inheritdoc />
        public string Username
        {
            get
            {
                var emailClaim = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email);
                if (emailClaim != null) return emailClaim;

                var name = _httpContextAccessor.HttpContext?.User?.Identity?.Name;
                if (name != null) return name;

                if (_fallbackUsername != null)
                {
                    return _fallbackUsername;
                }

                // Fallback for Development/testing when not authorized/authenticated
                var httpContext = _httpContextAccessor.HttpContext;
                if (httpContext != null)
                {
                    try
                    {
                        var db = httpContext.RequestServices.GetService(typeof(IApplicationDbContext)) as IApplicationDbContext;
                        if (db != null)
                        {
                            var firstUserEmail = db.Users.Select(u => u.Email).FirstOrDefault();
                            if (firstUserEmail != null)
                            {
                                _fallbackUsername = firstUserEmail;
                                return firstUserEmail;
                            }
                        }
                    }
                    catch
                    {
                        // Safely suppress database concurrency / busy context exceptions during SaveChangesAsync
                    }
                }
                return "System";
            }
        }

        /// <inheritdoc />
        public string IpAddress => 
            _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        /// <inheritdoc />
        public string UserAgent => 
            _httpContextAccessor.HttpContext?.Request?.Headers["User-Agent"].ToString() ?? "Unknown";
    }
}
