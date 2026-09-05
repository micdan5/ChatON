using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Abstractions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Claims;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using Webserver.Backend;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Webserver.Services
{
    public class Authentication
    {
        private readonly IOpenIddictApplicationManager _applicationManager;

        public async Task LogMeIn(HttpContext httpContext, int ID)
        {
            var claims = new List<Claim>
            {
            new Claim(ClaimTypes.NameIdentifier, ID.ToString()),
            };

            var identity = new ClaimsIdentity(
        claims,
        CookieAuthenticationDefaults.AuthenticationScheme);

    var principal = new ClaimsPrincipal(identity);

    await httpContext.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        principal,
        new AuthenticationProperties
        {
            IsPersistent = true,
            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(12)
        });
        }
    }
}