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
    public class UsersController : Controller
    {
        Configuration C = new Configuration();
        Hasher H = new Hasher();
        Users U = new Users();

        [HttpGet("/v2/profile/user/user/{userID:int}")]
        public async Task<IActionResult> UserProfile(int userID)
        {
            var validuser = await U.GetUsername(userID);
            if (!String.IsNullOrEmpty(validuser))
            {
                string email = await U.GetEmail(userID);
                string countryCode = "US";
                string xml = $"<user><loginID>{email}</loginID>" +
                     $"<countryCode>{countryCode}</countryCode></user>";
                return Content(xml, "application/xml");
            }
            return BadRequest("User Doesnt exist.");
        }

    }
}
