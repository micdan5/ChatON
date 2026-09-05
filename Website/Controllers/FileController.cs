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
    public class FileController : Controller
    {
        Configuration C = new Configuration();
        OAuth2 O = new OAuth2();
        ProfileImages P = new ProfileImages();
        Users U = new Users();
        Files F = new Files();

        [HttpPost("/file")]
        public async Task<IActionResult> fileUpload(
            [FromQuery] string? uid,
            [FromQuery] string? imei,
            [FromQuery] string? filename,
            [FromQuery] string? contenttype,
            [FromQuery] string? option,
            [FromQuery] string? filepart,
            [FromQuery] string? filesize)
        {
            var confirm = await O.ValidateAccessToken(uid);
            if (confirm > 0 || User?.Identity?.IsAuthenticated == true)
            {
                using var buffer = new System.IO.MemoryStream();
                await Request.Body.CopyToAsync(buffer, Request.HttpContext.RequestAborted);
                var imageBytes = buffer.ToArray();

                    try
                    {
                        var pfploc = await F.UploadFileToCDN(buffer, uid, filename);
                    Console.WriteLine(pfploc);
                        try
                        {
                            if (await F.IsValidFile(pfploc))
                            {
                            return Ok();
                            }
                            return BadRequest("Invalid File.");
                        }
                        catch (Exception E)
                        {
                            Console.WriteLine(E);
                            return BadRequest("An Error Occurred.");
                        }
                    }
                    catch (Exception E)
                    {
                        Console.WriteLine(E);
                    }
                    return BadRequest("An Error Occurred.");
            }
            return Unauthorized();
        }
    }
}
