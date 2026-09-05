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
    public class MobileController : Controller
    {
        Configuration C = new Configuration();
        OAuth2 O = new OAuth2();
        [HttpGet("/mobile/account/check.do")]
        public async Task<IActionResult> ClientAuthCheck(
            [FromQuery] string? serviceID,
            [FromQuery] string? actionID,
            [FromQuery] string? countryCode,
            [FromQuery] string? languageCode,
            [FromQuery] string? returnType,
            [FromQuery] string? code)
        {
            /*Console.WriteLine(serviceID);
            Console.WriteLine(actionID);
            Console.WriteLine(countryCode);
            Console.WriteLine(languageCode);
            Console.WriteLine(returnType);*/
            // p62020g0mz = WinRT client
            if (actionID == "StartOAuth2" && User?.Identity?.IsAuthenticated == false)
            {
                TempData["CameFromClient"] =  true;
                return RedirectToPage("/auth/login");
            }
            if (actionID == "SignupAP" && User?.Identity?.IsAuthenticated == false)
            {
                TempData["CameFromClient"] = true;
                return RedirectToPage("/auth/register");
            }

            if (!String.IsNullOrEmpty(code))
            {
                return Ok();
            }

            if (User?.Identity?.IsAuthenticated == true)
            {
                var tempcode = Hasher.GenerateUrlSafeCode(32);
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                await O.SaveAuthCode(tempcode, userId, serviceID, DateTime.UtcNow.AddHours(5));
                Console.WriteLine(tempcode);
                return Redirect("/mobile/account/check.do?code=" + tempcode);
            }

            return Redirect("/mobile/account/userVerifySSN.do");
        }

        [HttpGet("/mobile/account/userVerifySSN.do")]
        public async Task<IActionResult> StubSSNController()
        {
            return View("~/Pages/Index.cshtml");
        }

        [HttpGet("/mobile/account/validateclientusercode")]
        public async Task<IActionResult> validateclientuser([FromQuery] string? serviceID)
        {
            return View("~/Pages/Index.cshtml");
        }

    }
}
