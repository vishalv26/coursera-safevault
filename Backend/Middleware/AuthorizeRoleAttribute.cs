using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace SafeVault.Backend.Middleware
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
    public class AuthorizeRoleAttribute : Attribute, IAsyncActionFilter
    {
        private readonly string[] _roles;
        public AuthorizeRoleAttribute(params string[] roles)
        {
            _roles = roles;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var httpContext = context.HttpContext;
            if (!httpContext.Items.TryGetValue("Role", out var roleObj) || roleObj == null)
            {
                context.Result = new UnauthorizedResult();
                return;
            }
            var role = roleObj.ToString();
            if (_roles.Length > 0 && !_roles.Contains(role))
            {
                context.Result = new ForbidResult();
                return;
            }
            await next();
        }
    }
}
