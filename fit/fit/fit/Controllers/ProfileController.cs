using fit.Attributes;
using fit.DTOs;
using fit.Services;
using System;
using System.Linq;
using System.Security.Claims;
using System.Web.Http;

namespace fit.Controllers
{
    [RoutePrefix("api/profile")]
    public class ProfileController : ApiController
    {
        private readonly IProfileService _profileService;

        public ProfileController(IProfileService profileService)
        {
            _profileService = profileService;
        }

        [HttpGet]
        [Route("")]
        [JwtAuthorize]
        public IHttpActionResult GetProfile()
        {
            var principal = (ClaimsPrincipal)User;
            var userIdClaim = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            var roleClaim = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);

            if (userIdClaim == null) return Unauthorized();

            var userId = Guid.Parse(userIdClaim.Value);
            var role = roleClaim?.Value ?? string.Empty;

            var profile = _profileService.GetProfile(userId, role);
            if (profile == null) return NotFound();

            return Ok(profile);
        }

        [HttpPut]
        [Route("")]
        [JwtAuthorize]
        public IHttpActionResult PutProfile([FromBody] UpdateProfileRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var principal = (ClaimsPrincipal)User;
            var userIdClaim = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            var roleClaim = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);

            if (userIdClaim == null) return Unauthorized();

            var userId = Guid.Parse(userIdClaim.Value);
            var role = roleClaim?.Value ?? string.Empty;

            _profileService.UpdateProfile(userId, role, request);
            return Ok();
        }
    }
}
