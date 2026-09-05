using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Net.Http;
using System.Net.NetworkInformation;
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
    public class ProfileController : Controller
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
        Users U = new Users();
        Validator V = new Validator();
        private readonly HttpService _httpService;
        public ProfileController(HttpService httpService)
        {
            _httpService = httpService;
        }
        ProfileImages P = new ProfileImages();
        Files F = new Files();

        [HttpGet("/profile/historyimage/list")]
        public async Task<IActionResult> PFPHistorylist(
            [FromQuery] string? uid,
            [FromQuery] string? imei,
            [FromQuery] string? startidx,
            [FromQuery] string? starttime)
        {
            var confirm = await O.ValidateAccessToken(uid);
            if (confirm > 0 || User?.Identity?.IsAuthenticated == true)
            {
                string genbxml = "";
                var pfps = await P.GetAllPFPs(confirm);
                foreach (int pfp in pfps)
                {
                    genbxml += await P.GeneratePFPHistoryXML(confirm, pfp);
                }
                var xml =
                    $"<root>" +
                        $"{genbxml}" +
                    $"</root>";
                /*if (genbxml == "" || genbxml == "User Doesnt Exist.")
                {
                    return Ok();
                }
                    return Content(xml, "application/xml");*/
                if (genbxml == "" || genbxml == "User Doesnt Exist.")
                {
                    xml =
                  $"<root>" +
                      $"<profileimagelist></profileimagelist>" +
                  $"</root>";
                }
                return Content(xml, "application/xml");
            }
            return Unauthorized();
        }

        [HttpPost("/profile/setimage")]
        public async Task<IActionResult> SetPFP(
    [FromQuery] string? uid,
    [FromQuery] string? imei)
        {
            var confirm = await O.ValidateAccessToken(uid);
            if (confirm > 0 || User?.Identity?.IsAuthenticated == true)
            {
                try
                {
                    var xml = await ReadBodyXmlAsync();

                    // client should have already uploaded the image, we need to check if thats true and proceed
                    var values = new List<string>
                    {
                        xml.Element("profileimageid")?.Value
                    };
                        // in client we trust
                        if (await P.IsPFPImageValid(int.Parse(values[0])))
                        {
                        // must add with the url
                            P.AddProfileImageToUser(confirm, int.Parse(values[0]));
                            var genxml = await P.UserPFPConfirmXML(int.Parse(values[0]), uid);
                            var xmlr =
                  $"<result>" +
                    $"<status>0</status>" +
                    $"{genxml}" +
                  $"</result>";

                            return Content(xmlr, "application/xml");
                        }
                    return Content(ErrorCodes.GenErrorXML("Profile Image Does Not Exist.", 400), "application/xml");
                }
                catch (Exception E)
                {
                    Console.WriteLine(E);
                    return Content(ErrorCodes.GenErrorXML("An Error Occurred.", 500), "application/xml");
                }
            }
            return Unauthorized();
        }

        [HttpPost("/profile/historyimage/add")]
        public async Task<IActionResult> AddPFP(
            [FromQuery] string? uid,
            [FromQuery] string? imei)
        {
            var confirm = await O.ValidateAccessToken(uid);
            Console.WriteLine(confirm);
            if (confirm > 0 || User?.Identity?.IsAuthenticated == true)
            {
                try
                {
                    var xml = await ReadBodyXmlAsync();

                    // client should have already uploaded the image, we need to check if thats true and proceed
                    var values = new List<string>
                    {
                        xml.Element("profileimageurl")?.Value,
                        xml.Element("contenttype")?.Value,
                        xml.Element("hosturl")?.Value
                    };
                    var fullpath = values[0];
                    Console.WriteLine(fullpath);
                    // close one
                    if (await _httpService.CheckUrl(values[2] + fullpath))
                    {
                        Console.WriteLine(fullpath);
                        // in client we trust
                        if (values[1].Contains("image"))
                        {
                            // must add with the url
                            var pfpid = await P.AddProfileImage(confirm, fullpath);
                            var genxml = await P.GeneratePFPInfoXML(pfpid);
                            var xmlr =
                  $"<result>" +
                    $"<status>0</status>" +
                    $"{genxml}" +
                  $"</result>";

                            return Content(xmlr, "application/xml");
                        }
                        return Content(ErrorCodes.GenErrorXML("Invalid Type.", 400), "application/xml");
                    }

                }
                catch (Exception E)
                {
                    Console.WriteLine(E);
                    return Content(ErrorCodes.GenErrorXML("An Error Occurred.", 500), "application/xml");
                }
                Console.WriteLine("i was authenticated.");
            }
            return Unauthorized();
        }

        [HttpGet("/profile")]
        public async Task<IActionResult> UserProfile(
            [FromQuery] string? uid,
            [FromQuery] string? imei,
            [FromQuery] string? timestamp)
        {
            var confirm = await O.ValidateAccessToken(uid);
            if (confirm > 0 || User?.Identity?.IsAuthenticated == true)
            {
                var username = await U.GetUsername(confirm);
                var status = await U.GetUserField(confirm, "status");
                var birthday = await U.GetUserField(confirm, "birthday");
                var email = await U.GetEmail(confirm);
                int imgstatus = await P.GetCurrentUserPFPState(confirm, long.Parse(timestamp));

                if (birthday == "birthday" || String.IsNullOrEmpty(birthday))
                {
                    birthday = "0000-00-00";
                }

                var xml =
                  $"<response>" +
                      $"<name>{username}</name>" +
                      $"<status>{status}</status>" +
                      $"<birthday>{birthday}</birthday>" +
                      $"<samsungemail>{email}</samsungemail>" +
                      $"<imgstatus>{imgstatus}</imgstatus>" +
                  $"</response>";

                return Content(xml, "application/xml");
            }
            return Unauthorized();
        }



        [HttpPost("/profile")]
        public async Task<IActionResult> SetUserSettings(
    [FromQuery] string? uid,
    [FromQuery] string? imei)
        {
            var confirm = await O.ValidateAccessToken(uid);
            if (confirm > 0 || User?.Identity?.IsAuthenticated == true)
            {
                var xml = await ReadBodyXmlAsync();
                List<string> values = new List<string>
                {

                };

                try
                {
                    values = new List<string>
                    {
                        xml.Element("name")?.Value,
                        xml.Element("status")?.Value,
                        xml.Element("birthday")?.Value
                    };
                }
                catch (Exception E)
                {
                    Console.WriteLine(E);
                    return Content(ErrorCodes.GenErrorXML("Invalid Request Body.", 400), "application/xml");
                }


                for (int i = 0; i < values.Count; i++)
                {
                    // it handles checking
                    values[i] = V.StripCDATA(values[i]);
                }

                if (!String.IsNullOrEmpty(values[2]) 
                    && !Regex.IsMatch(values[2], @"^[a-zA-Z]+$") 
                    && values[2].Contains('-') && values[2].Length < 11 && values[2].Length > 4)
                {
                    await U.UpdateUserField(confirm, "birthday", values[2]);
                }
                else
                {
                    return Content(ErrorCodes.GenErrorXML("Invalid Birthday.", 400), "application/xml");
                }
                if (!String.IsNullOrEmpty(values[0]) && values[0].Length < int.Parse(C.ReadConfigValue("Settings:MaxUsernameCharacterLimit")) && Regex.IsMatch(values[2], @"^[a-zA-Z]+$"))
                {
                    await U.UpdateUserField(confirm, "username", values[0]);
                }
                // sometimes it returns birthday as the first one
                if (!String.IsNullOrEmpty(values[0]) && values[0].Contains('-') && values[0].Length < 11 && !Regex.IsMatch(values[2], @"^[a-zA-Z]+$"))
                {
                    await U.UpdateUserField(confirm, "birthday", values[0]);
                }
                // hmm
                else
                {
                    return Content(ErrorCodes.GenErrorXML("Invalid Username.", 400), "application/xml");
                }
                if (!String.IsNullOrEmpty(values[0]) && values[0].Length < int.Parse(C.ReadConfigValue("Settings:MaxStatusCharacterLimit")))
                {
                    await U.UpdateUserField(confirm, "status", values[0]);
                }
                else
                {
                    return Content(ErrorCodes.GenErrorXML("Invalid Status.", 400), "application/xml");
                }

                return Ok();

            }
            return Unauthorized();
        }

        [HttpPost("/profileimage")]
        public async Task<IActionResult> UserProfilePost(
            [FromQuery] string? uid,
            [FromQuery] string? imei)
        {
            var confirm = await O.ValidateAccessToken(uid);
            if (confirm > 0 || User?.Identity?.IsAuthenticated == true)
            {
                using var buffer = new System.IO.MemoryStream();
                await Request.Body.CopyToAsync(buffer, Request.HttpContext.RequestAborted);
                var imageBytes = buffer.ToArray();

                buffer.Position = 0;
                var valid = await F.IsValidFile(imageBytes);
                if (!valid)
                {
                    return BadRequest("Invalid Image.");
                }

                try
                {
                    buffer.Position = 0;
                    var pfploc = await F.UploadImageToCDN(buffer, uid);
                }
                catch (Exception E)
                {
                    Console.WriteLine(E);
                }
                return Ok();
            }
            return Unauthorized();
        }

        [HttpGet("/profileimage")]
        public async Task<IActionResult> UserProfileGet(
    [FromQuery] string? uid,
    [FromQuery] string? imei,
    [FromQuery] string? size,
    [FromQuery] string? timestamp)
        {
            var confirm = await O.ValidateAccessToken(uid);
            if (confirm > 0 || User?.Identity?.IsAuthenticated == true)
            {
                var pfpid = await P.GetCurrentlyUsedPFP(confirm);
                string pfpurl = await P.GetPFPField(pfpid, "ImagePath");
                var pfploc = Path.Combine(C.ReadConfigValue("CDN:FileWWWrootLoc"), pfpurl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                Image pfp = Image.FromFile(pfploc);
                if (!String.IsNullOrEmpty(size))
                {
                    if (int.Parse(size) < int.Parse(C.ReadConfigValue("Assets:PFPMaxRes")))
                    {
                        pfp = F.ResizeImage(pfp, new Size(int.Parse(size), int.Parse(size)));
                        using var ms = new MemoryStream();

                        pfp.Save(ms, ImageFormat.Jpeg);

                        return File(
                            ms.ToArray(),
                            "image/jpeg");
                    }
                    else
                    {
                        return BadRequest("Invalid Image Size.");
                    }
                }
                else
                {
                    // Ai told to use this as rwgular file function couldnt locate the file? 
                    return PhysicalFile(
                            pfploc,
                            // TODO: Add A function for getting file type
                            "image/jpeg");
                }
            }
            return Unauthorized();
        }


        [HttpGet("/privacy")]
        public async Task<IActionResult> UserPrivacy(
    [FromQuery] string? uid,
    [FromQuery] string? imei,
    [FromQuery] string? type)
        {
            var confirm = await O.ValidateAccessToken(uid);
            if (confirm > 0)
            {
                string genbxml = "";
                if (type == "phonenumber")
                {
                    genbxml += await U.GenerateUserPrivacyXML(confirm, "showphonenumber");
                }
            var xml =
                $"<privacy>" +
                    $"{genbxml}" +
                $"</privacy>";
            if (genbxml == "" || genbxml == "User Doesnt Exist.")
            {
                xml =
                $"<privacy>" +
                $"</privacy>";
            }
            return Content(xml, "application/xml");
        }
            return Unauthorized();
        }
    }
}


