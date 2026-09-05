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
    public class MemoController : Controller
    {
        Configuration C = new Configuration();
        OAuth2 O = new OAuth2();
        Users U = new Users();
        Buddies B = new Buddies();
        Memos M = new Memos();

        [HttpGet("/memo/list/{userID:int}")]
        public async Task<IActionResult> MemosList(
            [FromQuery] string? uid,
            [FromQuery] string? imei,
            [FromQuery] string? count,
            [FromQuery] string? fulltext,
            [FromQuery] string? length,
            [FromQuery] string? timestamp,
            int userID)
        {
            var confirm = await O.ValidateAccessToken(uid);
            if (!String.IsNullOrEmpty(await U.GetUsername(userID)))
            {
                bool.TryParse(fulltext, out var shalltruncate);
                if (confirm > 0 || User?.Identity?.IsAuthenticated == true)
                {
                    bool isblind = Convert.ToBoolean(await U.GetUserField(confirm, "blind"));
                    string genbxml = "";
                    var buddies = await B.GetBuddies(userID);
                    foreach (int bud in buddies)
                    {
                        genbxml += M.GenerateMemoXML(userID, shalltruncate, long.Parse(timestamp), int.Parse(length));
                    }
                    var xml =
                        $"<response>" +
                            $"<memolist isblind=\"{isblind}\">" +
                                $"{genbxml}" +
                            $"</memolist>" +
                        $"</response>";
                    if (genbxml == "" || genbxml == "User Doesnt Exist.")
                    {
                        xml =
                      $"<response>" +
                            $"<memolist isblind=\"{isblind}\">" +
                            $"</memolist>" +
                        $"</response>";
                    }
                    return Content(xml, "application/xml");
                }
                return Unauthorized();
            }
            return BadRequest("Non Existent User.");
        }
    }
}
