using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;
using Webserver.Backend;
using Webserver.Services;

namespace Webserver.Controllers
{
    [ApiController]
    public class BuddiesController : Controller
    {
        // TODO: Find a better place
        private async Task<XElement?> ReadBodyXmlAsync()
        {
            Request.EnableBuffering();
            Request.Body.Position = 0;
            using var reader = new StreamReader(Request.Body, leaveOpen: true);
            var text = await reader.ReadToEndAsync();
            Request.Body.Position = 0;
            if (string.IsNullOrWhiteSpace(text)) return null;
            try { return XElement.Parse(text); }
            catch (Exception) { return null; }
        }

        Configuration C = new Configuration();
        OAuth2 O = new OAuth2();
        Buddies B = new Buddies();

        [HttpGet("/v5/buddies")]
        public async Task<IActionResult> Buddies(
            [FromQuery] string? uid,
            [FromQuery] string? imei,
            [FromQuery] string? mode,
            [FromQuery] string? item,
            [FromQuery] string? timestamp)
        {
                long newTimestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                long convertedtime = long.Parse(timestamp ?? "0");
                var confirm = await O.ValidateAccessToken(uid);
                if (convertedtime == 0 || await B.DidBuddiesChange(confirm, newTimestamp))
                {
                    if (confirm > 0)
                    {
                        string genbxml = "";
                        var buddies = await B.GetBuddies(confirm);
                        foreach (int buddy in buddies)
                        {
                            genbxml += B.GenerateUserInfoXML(confirm, buddy);
                        }
                        var xml =
                            $"<response>" +
                                $"<timestamp>{newTimestamp}</timestamp>" +
                                $"{genbxml}" +
                            $"</response>";
                        if (genbxml == "" || genbxml == "User Doesnt Exist.")
                        {
                          xml =
                        $"<response>" +
                            $"<timestamp>{newTimestamp}</timestamp>" +
                        $"</response>";
                        }
                        await B.LogBuddiesWithTimeStamp(confirm, newTimestamp);
                        return Content(xml, "application/xml");
                    }
                }
                else
                {
                return NoContent();
                }

                return Unauthorized();

        }

        [HttpPost("/v6/buddy")]
        public async Task<IActionResult> GetBuddieFromPh(
    [FromQuery] string? uid,
    [FromQuery] string? imei,
    [FromQuery] string? mode)
        {
            var confirm = await O.ValidateAccessToken(uid);
                if (confirm > 0)
                {
                var xmlb = await ReadBodyXmlAsync();
                List<string> values = new List<string>
                {

                };

                try
                {
                    values = new List<string>
                    {
                        xmlb.Element("address")?.Value
                    };
                }
                catch (Exception E)
                {
                    Console.WriteLine(E);
                    return Content(ErrorCodes.GenErrorXML("Invalid Request Body.", 400), "application/xml");
                }
                if (mode == "preview")
                {
                    string genbxml = "";
                    var users = await B.GetusersFromField(values[0]);
                    foreach (int user in users)
                    {
                        genbxml += await B.GenerateUserInfoXMLV2(confirm, user);
                    }
                    if (users.Length == 0 || users == null)
                    {
                        // this is a phone number, i need to trim the country code too. i dont support real phone numbers yet
                        values[0] = values[0].Replace("+1", "");
                        values[0] = Regex.Replace(values[0], "[^0-9.]", "");
                        if (!String.IsNullOrEmpty(values[0]) || !String.IsNullOrWhiteSpace(values[0]))
                        {
                            genbxml += await B.GenerateUserInfoXMLV2(confirm, int.Parse(values[0]));
                        }
                        else
                        {
                            return BadRequest("Invalid Phone Number.");
                        }
                    }
                    var xml =
                        $"<response>" +
                            $"{genbxml}" +
                        $"</response>";
                    if (genbxml == "" || genbxml == "User Doesnt Exist.")
                    {
                        return NoContent();
                    }
                    return Content(xml, "application/xml");
                }
                return BadRequest();
                }

            return Unauthorized();

        }

        [HttpGet("/buddy/group/all")]
        public async Task<IActionResult> BuddyGroups(
        [FromQuery] string? uid,
        [FromQuery] string? imei,
        [FromQuery] string? mode)
        {
            var confirm = await O.ValidateAccessToken(uid);
                if (confirm > 0)
                {
                    string genbxml = "";
                    var buddies = await B.GetBuddies(confirm);
                    foreach (int buddy in buddies)
                    {
                        genbxml += B.GenerateBuddyGroupXML(confirm, buddy);
                    }
                    var xml =
                        $"<response>" +
                            $"{genbxml}" +
                        $"</response>";
                    if (genbxml == "" || genbxml == "User Doesnt Exist.")
                    {
                        xml =
                      $"<response>" +
                      $"</response>";
                    }
                    return Content(xml, "application/xml");
                }

            return Unauthorized();

        }

        [HttpGet("/buddyrecommendee/list")]
        public async Task<IActionResult> RecommendedPeople(
        [FromQuery] string? uid,
        [FromQuery] string? imei)
        {
            // this is a weird situation, i dont have how to recommend
            // as i dont base around phone numbers
            // i can add linking to something like discord in frontend and use that
            var confirm = await O.ValidateAccessToken(uid);
            if (confirm > 0)
            {
                /*string genbxml = "";
                var buddies = await B.GetBuddies(confirm);
                foreach (int buddy in buddies)
                {
                    genbxml += B.GenerateBuddyGroupXML(confirm, buddy);
                // <recommendee ruserid="phonenumber" rname="username" />
                }
                var xml =
                    $"<buddyrecommendees>" +
                        $"{genbxml}" +
                    $"</buddyrecommendees>";
                */
                return NoContent();
                //return Content(xml, "application/xml");
            }

            return Unauthorized();

        }
    }
}
