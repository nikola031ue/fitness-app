using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading;
using System.Web.Http;
using System.Web.Http.Controllers;
using fit.Infrastructure;

namespace fit.Attributes
{
    /// <summary>
    /// Validates the JWT Bearer token on every decorated controller or action.
    /// Usage:  [JwtAuthorize]                    — any authenticated user
    ///         [JwtAuthorize(Roles = "Admin")]    — Admin only
    ///         [JwtAuthorize(Roles = "Admin,Coach")] — Admin or Coach
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public class JwtAuthorizeAttribute : AuthorizeAttribute
    {
        public override void OnAuthorization(HttpActionContext actionContext)
        {
            if (SkipAuthorization(actionContext))
                return;

            var token = ExtractToken(actionContext.Request);

            if (string.IsNullOrEmpty(token))
            {
                Challenge(actionContext);
                return;
            }

            var principal = JwtHelper.ValidateToken(token);

            if (principal == null)
            {
                Challenge(actionContext);
                return;
            }

            Thread.CurrentPrincipal = principal;
            actionContext.RequestContext.Principal = principal;

            if (!string.IsNullOrEmpty(Roles))
            {
                var allowedRoles = Roles.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                        .Select(r => r.Trim());

                if (!allowedRoles.Any(r => principal.IsInRole(r)))
                {
                    actionContext.Response = actionContext.Request.CreateErrorResponse(
                        HttpStatusCode.Forbidden,
                        "You do not have permission to access this resource.");
                    return;
                }
            }
        }

        private static string ExtractToken(HttpRequestMessage request)
        {
            var authHeader = request.Headers.Authorization;
            if (authHeader == null || !authHeader.Scheme.Equals("Bearer", StringComparison.OrdinalIgnoreCase))
                return null;

            return authHeader.Parameter;
        }

        private static bool SkipAuthorization(HttpActionContext actionContext)
        {
            return actionContext.ActionDescriptor.GetCustomAttributes<AllowAnonymousAttribute>().Any()
                || actionContext.ControllerContext.ControllerDescriptor.GetCustomAttributes<AllowAnonymousAttribute>().Any();
        }

        private static void Challenge(HttpActionContext actionContext)
        {
            actionContext.Response = actionContext.Request.CreateErrorResponse(
                HttpStatusCode.Unauthorized,
                "Authorization token is missing or invalid.");
        }
    }
}
