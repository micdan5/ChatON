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
    public class AuthController : Controller
    {
        Configuration C = new Configuration();
        OAuth2 O = new OAuth2();
        Hasher H = new Hasher();

        [HttpPost("/auth/oauth2/token")]
        public async Task<IActionResult> OAuth2TokenC(
            [FromQuery] string? grant_type,
            [FromQuery] string? code,
            [FromQuery] string? client_id,
            [FromQuery] string? client_secret)

        {
            if (client_secret != C.ReadConfigValue("Settings:CLIENT_SECRET"))
            {
                return BadRequest("Client Secret Isnt Valid");
            }
            if (client_id != C.ReadConfigValue("Settings:CLIENT_ID"))
            {
                return BadRequest("Client Id Isnt Valid");
            }


                var userId = await O.ConsumeAuthCode(code);
            if (userId is null)
                return BadRequest(new { error = "invalid_grant" });

            var accessToken = Hasher.GenerateUrlSafeCode(32);
            var expiresAt = DateTime.UtcNow.AddHours(24);
            await O.SaveAccessToken(accessToken, userId.Value, client_id!, expiresAt);

            var refreshToken = await O.SaveRefreshToken(userId.Value, client_id!);

            return Ok(new
            {
                access_token = accessToken,
                token_type = "bearer",
                access_token_expires_in = "3600",
                expires_in = "3600",
                refresh_token = refreshToken,
                refresh_token_expires_in = "86400",
                userId = userId.Value.ToString()
            });
        }

    }
}
