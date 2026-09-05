using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Webserver.Backend;
using Webserver.Services;

namespace Webserver.Controllers
{
    [ApiController]
    public class AuthRedirectController : Controller
    {
        [HttpGet("/")]
        public IActionResult HandleIndex()
        {
            return View("~/Pages/Index.cshtml");
        }

        [HttpGet("login")]
        public IActionResult HandleLogin()
        {
            if (User?.Identity?.IsAuthenticated == true)
            {
                return Redirect("/");
            }

            return RedirectToPage("/auth/login");
        }

        [HttpGet("register")]
        public IActionResult HandleRegister()
        {
            if (User?.Identity?.IsAuthenticated == true)
            {
                return Redirect("/");
            }

            return RedirectToPage("/auth/register");
        }
    }
}
