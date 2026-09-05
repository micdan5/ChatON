using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Webserver.Backend;
using Webserver.Services;

namespace Webserver.Controllers
{
    [ApiController]
    public class InboxController : Controller
    {
        Configuration C = new Configuration();
        OAuth2 O = new OAuth2();
        ProfileImages P = new ProfileImages();

        [HttpGet("/inboxes")]
        public async Task<IActionResult> PFPHistorylist(
            [FromQuery] string? uid,
            [FromQuery] string? imei,
            [FromQuery] string? sessionid)
        {
            // sad but there is no chat or message model yet
            var confirm = await O.ValidateAccessToken(uid);
            if (confirm > 0 || User?.Identity?.IsAuthenticated == true)
            {
                return NoContent();
            }
            return Unauthorized();
        }
    }
}
