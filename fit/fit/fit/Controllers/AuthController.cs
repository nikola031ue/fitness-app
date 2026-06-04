using System.Net;
using System.Web.Http;
using fit.Attributes;
using fit.DTOs;
using fit.Services;

namespace fit.Controllers
{
    /// <summary>
    /// Handles user registration and authentication.
    /// Base route: api/auth
    /// </summary>
    [RoutePrefix("api/auth")]
    public class AuthController : ApiController
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Register a new user.
        /// POST api/auth/register
        /// </summary>
        [HttpPost]
        [Route("register")]
        [AllowAnonymous]
        public IHttpActionResult Register(RegisterRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = _authService.Register(request);

            if (result == null)
                return Content(HttpStatusCode.Conflict, new { message = "An account with this email already exists." });

            return Content(HttpStatusCode.Created, result);
        }

        /// <summary>
        /// Authenticate and receive a JWT token.
        /// POST api/auth/login
        /// </summary>
        [HttpPost]
        [Route("login")]
        [AllowAnonymous]
        public IHttpActionResult Login(LoginRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = _authService.Login(request);

            if (result == null)
                return Content(HttpStatusCode.Unauthorized, new { message = "Invalid email or password." });

            return Ok(result);
        }

        /// <summary>
        /// Returns the current authenticated user's profile.
        /// GET api/auth/me
        /// </summary>
        [HttpGet]
        [Route("me")]
        [JwtAuthorize]
        public IHttpActionResult Me()
        {
            return Ok(new
            {
                id = User.Identity.Name,
                role = ((System.Security.Claims.ClaimsPrincipal)User)
                           .FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value
            });
        }
    }
}
