using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace SafeVault.Backend.Middleware
{
    // Simple development-only middleware that reads X-User and X-Role headers and populates HttpContext.Items.
    // This simulates authentication for demo/testing and should be replaced by real auth (JWT, Identity) in production.
    public class FakeAuthMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<FakeAuthMiddleware> _logger;

        public FakeAuthMiddleware(RequestDelegate next, ILogger<FakeAuthMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var user = context.Request.Headers["X-User"].FirstOrDefault();
            var role = context.Request.Headers["X-Role"].FirstOrDefault();
            if (!string.IsNullOrEmpty(user)) context.Items["User"] = user;
            if (!string.IsNullOrEmpty(role)) context.Items["Role"] = role;
            _logger.LogInformation("FakeAuth: user={User} role={Role}", user, role);
            await _next(context);
        }
    }
}
