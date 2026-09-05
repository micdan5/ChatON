using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Linq;
using System.Xml.Serialization;
using Webserver.Backend;
using Webserver.Services;

namespace Webserver.Controllers
{


    [ApiController]
    public class MiscController : Controller
    {
        // make static maybe
        OAuth2 O = new OAuth2();
        Users U = new Users();
        Configuration C = new Configuration();
        Versions V = new Versions();
        DeviceRegister D = new DeviceRegister();

        [HttpGet("/prov4")]
        public async Task<IActionResult> Prov(
            [FromQuery] string? imei,
            [FromQuery] string? imsi,
            [FromQuery] string? model,
            [FromQuery] string? platform,
            [FromQuery] string? clientversion,
            [FromQuery] string? osversion)
        {
            var expdate = 1893456000000;
            var msisdn = 1234567890;
            var scheme = Request.Scheme;
            var host = Request.Host;

            var authority = host.Value;
            string xml =
                $"<response>" +
                    $"<expdate>{expdate}</expdate>" +
                    $"<msisdn>{msisdn}</msisdn>" +
                    $"<primary name=\"message\" address=\"{authority}\" port=\"{host.Port}\" />" +
                    $"<primary name=\"contact\" address=\"{authority}\" port=\"{host.Port}\" />" +
                    $"<primary name=\"file\" address=\"{authority}\" port=\"{host.Port}\" />" +
                    $"<primary name=\"sms\" address=\"{authority}\" port=\"{host.Port}\" />" +
                $"</response>";
            return Content(xml, "application/xml");
        }

        [HttpGet("/mapping/info")]
        public async Task<IActionResult> IMEIMap(
           [FromQuery] string? uid,
           [FromQuery] string? imei)
        {
            var confirm = await O.ValidateAccessToken(uid);
            if (confirm > 0 || User?.Identity?.IsAuthenticated == true)
            {
                string xml = "";
                string genxml = "";
                var allimeis = await D.GetAllUserIMEIs(confirm);
                foreach (string imei1 in allimeis)
                {
                    genxml += D.GenerateDeviceMapXML(confirm, imei1, imei);
                }
                if (!String.IsNullOrEmpty(allimeis[0]))
                {
                    xml =
                        $"<response>" +
                            $"{genxml}" +
                        $"</response>";
                }
                else
                {
                    return NoContent();
                }
                return Content(xml, "application/xml");
            }
            else
            {
                return Unauthorized();
            }
        }

        [HttpPost("/reg/ssa")]
        public async Task<IActionResult> Reg()
        {
            Request.EnableBuffering();

            string body;
            using (var reader = new StreamReader(Request.Body, Encoding.UTF8, leaveOpen: true))
            {
                body = await reader.ReadToEndAsync();
            }

            Request.Body.Position = 0;
            body = body.Trim();

            try
            {
                if (string.IsNullOrEmpty(body))
                {
                    return BadRequest("Empty body");
                }

                var xmlElement = XElement.Parse(body);

                string? authcode = (string?)xmlElement.Element("authcode");
                string? email = (string?)xmlElement.Element("emailsamsung");
                string? name = (string?)xmlElement.Element("name");

                if (String.IsNullOrWhiteSpace(authcode))
                {
                    return BadRequest("Empty Auth Code.");
                }

                var confirm = await O.ValidateAccessToken(authcode);
                if (confirm > 0)
                {
                    // user is there but non registered email, not sure how is it possible
                    var email1 = await U.GetEmail(confirm);
                    //User Does not Exist
                    if (String.IsNullOrWhiteSpace(email1) || email1 == "User Does not Exist")
                    {
                        return BadRequest("Non Existent Email.");
                    }

                    var email2 = await U.GetIDByEmail(email);
                    if (String.IsNullOrWhiteSpace(email1) || email2 < 1)
                    {
                        return BadRequest("Email isnt registered.");
                    }

                    if (!String.IsNullOrWhiteSpace(name))
                    {
                        await U.OverrideUsername(confirm, name);
                    }
                    // everything is done, return
                    string response =
                    $"<response>" +
                        $"<uid>{authcode}</uid>" +
                        $"<chatonid>{confirm}</chatonid>" +
                    $"</response>";
                    return Content(response, "application/xml");
                }
                else
                {
                    return BadRequest("Invalid AuthCode");
                }
            }
            catch (XmlException ex)
            {
                return BadRequest($"Invalid XML: {ex.Message}\nBody: {body}");
            }

            return BadRequest("Something went wrong.") /*Content(xml, "application/xml")*/;
        }

        [HttpGet("/version")]
        public async Task<IActionResult> Version(
            [FromQuery] string? uid,
            [FromQuery] string? version,
            [FromQuery] string? regid,
            [FromQuery] string? pushtype,
            [FromQuery] string? securityid,
            [FromQuery] string? secretkey,
            [FromQuery] string? timestamp)
        {
            if (!String.IsNullOrWhiteSpace(uid))
            {
                Console.WriteLine(uid);
                var user = await O.ValidateAccessToken(uid);
                Console.WriteLine(user);
                if (user > 0)
                {
                    // it can be empty if you prefer
                    var encryptionkey = C.ReadConfigValue("Settings:EncryptionKey");
                    var xml = 
                    $"<response>" +
                        $"<key>{encryptionkey}</key>" +
                    $"</response>";
                    return Content(xml, "application/xml");
                }
                else
                {
                    return Unauthorized();
                }
            }
            else
            {
                return BadRequest("Authentication Code Not Provided.");
            }
                return BadRequest("An error Occurred.");

        }

        [HttpGet("/version/versionnotidis")]
        public async Task<IActionResult> VersionRemind(
            [FromQuery] string? uid,
            [FromQuery] string? appversion,
            [FromQuery] string? regid,
            [FromQuery] string? pushtype,
            [FromQuery] string? securityid,
            [FromQuery] string? secretkey,
            [FromQuery] string? timestamp)
        {
            // it can be empty if you prefer
            var downloadurl = C.ReadConfigValue("Settings:DownloadURL");
            var latestversion = V.GetLatestVersion;
            bool needtoupdate = V.NeedToUpdate(appversion ?? "2.1.5");
            var xml =
            $"<response>" +
                $"<downloadurl>{downloadurl}</downloadurl>" +
                $"<newversion>{latestversion}</newversion>" +
                $"<isuptodate>{needtoupdate}</isuptodate>" +
                $"<iscritical>false</iscritical>" +
                $"<UTCtimestamp>{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}</UTCtimestamp>" +
            $"</response>";
            return Content(xml, "application/xml");


        }
    }
}
