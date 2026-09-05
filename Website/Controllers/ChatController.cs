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
    public class ChatController : Controller
    {
        OAuth2 O = new OAuth2();
        Chats C = new Chats();

        [HttpGet("/chat/infoall")]
        public async Task<IActionResult> ChatsList(
            [FromQuery] string? uid,
            [FromQuery] string? imei,
            [FromQuery] string? lastupdatetime)
        {
            long newTimestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            var confirm = await O.ValidateAccessToken(uid);
            if (await C.DidChatsChange(confirm, newTimestamp))
            {
                if (confirm > 0)
                {
                    string genbxml = "";
                    var chats = await C.GetChats(confirm);
                    foreach (int chat in chats)
                    {
                        genbxml += C.GenerateChatInfoXML(confirm, chat);
                    }
                    var xml =
                        $"<root>" +
                            $"lastupdatetime=\"{newTimestamp}\" " +
                            $"{genbxml}" +
                        $"</root>";
                    if (genbxml == "" || genbxml == "User Doesnt Exist.")
                    {
                        xml =
                      $"<root " +
                          $"lastupdatetime=\"{newTimestamp}\">" +
                      $"</root>";
                    }
                    await C.LogChatsWithTimeStamp(confirm, newTimestamp);
                    return Content(xml, "application/xml");
                }
            }
            else
            {
                var xml =
                      $"<root " +
                          $"lastupdatetime=\"{newTimestamp}\">" +
                      $"</root>";
                await C.LogChatsWithTimeStamp(confirm, newTimestamp);
                return Content(xml, "application/xml");
            }

            return Unauthorized();

        }

        [HttpGet("/grouppush")]
        public async Task<IActionResult> GroupPush(
        [FromQuery] string? uid,
        [FromQuery] string? imei)
        {
            var confirm = await O.ValidateAccessToken(uid);
            if (confirm > 0)
            {
                string genbxml = "";
                var chats = await C.GetChats(confirm);
                foreach (int chat in chats)
                {
                    genbxml += C.GenerateGroupPushXML(confirm, chat);
                }
                var xml =
                    $"<grouppush>" +
                        $"{genbxml}" +
                    $"</grouppush>";
                if (genbxml == "" || genbxml == "User Doesnt Exist.")
                {
                    xml =
                  $"<grouppush>" +
                  $"</grouppush>";
                }
                return Content(xml, "application/xml");
            }


            return Unauthorized();
        }
    }
}
