using fit.Attributes;
using fit.DTOs;
using fit.Services;
using System;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Web.Http;

namespace fit.Controllers
{
    [RoutePrefix("api/coachinfo")]
    public class CoachInfoController : ApiController
    {
        private readonly ICoachInfoService _coachInfoService;

        public CoachInfoController(ICoachInfoService coachInfoService)
        {
            _coachInfoService = coachInfoService;
        }

        [HttpPost]
        [Route("")]
        [JwtAuthorize]
        public IHttpActionResult SaveCoachInfo(CoachInfoRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userIdClaim = ((ClaimsPrincipal)User).Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            var userId = Guid.Parse(userIdClaim.Value);
            var result = _coachInfoService.Save(userId, request);

            return Content(HttpStatusCode.Created, result);
        }

        [HttpGet]
        [Route("{userId:guid}")]
        public IHttpActionResult GetByUserId(Guid userId)
        {
            var coach = _coachInfoService.GetByUserId(userId);
            if (coach == null)
                return NotFound();
            return Ok(coach);
        }

        [HttpGet]
        [Route("coaches")]
        [JwtAuthorize]
        public IHttpActionResult GetAll()
        {
            var coaches = _coachInfoService.GetAll();
            return Ok(coaches);
        }

        [HttpPost]
        [Route("media")]
        public IHttpActionResult UpdateProfileMedia([FromBody] UpdateProfileMediaRequest request)
        {
            _coachInfoService.UpdateProfileMedia(request);
            return Ok();
        }
    }
}
