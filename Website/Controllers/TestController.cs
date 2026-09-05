using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using Webserver.Backend;
using Webserver.Services;

namespace Webserver.Controllers
{
    [ApiController]
    public class TestController : ControllerBase
    {

        Buddies U = new Buddies();

        [HttpGet("test")]
        public async Task<IActionResult> Test()
        {
            await U.LogBuddiesWithTimeStamp(1, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
            //return Content(result, "application/xml");
            return Ok("d");
        }
    }
}