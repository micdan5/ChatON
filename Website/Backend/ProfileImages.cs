using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;
using Webserver.Services;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;


namespace Webserver.Backend
{
    public class ProfileImages
    {
        Database DB = new Database();
        readonly Lazy<Users> U = new(() => new Users());
        Configuration C = new Configuration();
        HttpService _httpService = new HttpService();
       
        public async Task<int> AddProfileImage(int ID, string fileloc)
        {
            var result = "";
            string[] variables =
            {
                "id",
                "ImagePath"
            };

            string[] values =
            {
                ID.ToString(),
                fileloc
            };

            // pass a function to validate the file loc, for now lets trust

            string command = $"INSERT INTO ProfileImagesTable (belongs_to, ImagePath) VALUES (@id, @ImagePath) RETURNING id";

            try
            {
                result = await DB.ExecuteCommandWithReturn(
                command,
                new[] { "id", "ImagePath" },
                new[] { ID.ToString(), fileloc });
                await AddProfileImageToUser(ID, int.Parse(result));
                var pfpid = await CheckPFP(fileloc);
                return pfpid;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return 0;
            }
        }

        public async Task<int> CheckPFP(string imagepath)
        {
            var result = "";
            string[] variables =
            {
                "ImagePath"
            };

            string[] values =
            {
                imagepath
            };

            string command = "SELECT id FROM ProfileImagesTable WHERE ImagePath = @ImagePath;";

            try
            {
                result = await DB.ExecuteCommandWithReturn(command, variables, values);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            try
            {
                if (Int32.Parse(result) > 0)
                {
                    return Int32.Parse(result);
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception Ex)
            {
                Console.WriteLine(Ex);
                return 0;
            }
            return 0;
        }

        public async Task<int> GetCurrentlyUsedPFP(int userID)
        {
            var result = "";
            string[] variables =
            {
                "id"
            };

            string[] values =
            {
                userID.ToString()
            };

            string command = $"SELECT profileimage FROM users WHERE id = @id";

            try
            {
                result = await DB.ExecuteCommandWithReturn(
                command,
                new[] { "id"},
                new[] { userID.ToString()});

                return int.Parse(result);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return 0;
            }
            return 0;
        }

        public async Task<long> GetCurrentlyUsedPFPTime(int userID)
        {
            var result = "";
            string[] variables =
            {
                "id"
            };

            string[] values =
            {
                userID.ToString()
            };

            string command = $"SELECT profileimagestime FROM users WHERE id = @id";

            try
            {
                result = await DB.ExecuteCommandWithReturn(
                command,
                new[] { "id" },
                new[] { userID.ToString() });

                return long.Parse(result);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return 0;
            }
            return 0;
        }

        public async Task<int[]> GetAllPFPs(int userID)
        {
            var result = "";
            string[] variables =
            {
                "id"
            };

            string[] values =
            {
                userID.ToString()
            };

            string command = $"SELECT profileimages FROM users WHERE id = @id";

            try
            {

                string returned = await DB.ExecuteCommandWithReturn(command, variables, values);
                returned = returned.Trim('{', '}');

                if (string.IsNullOrWhiteSpace(returned))
                {
                    return Array.Empty<int>();
                }

                string[] parts = returned.Split(',');

                return Array.ConvertAll(parts, int.Parse);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return new int[] { 0 };
            }
            return new int[] { 1 };
        }

        public async Task AddProfileImageToUser(int ID, int PFPID)
        {

            var result = "";
            string[] variables =
            {
                "user_id",
                "time",
                "pfpid"
            };

            string[] values =
            {
                ID.ToString(),
                DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(),
                PFPID.ToString()
            };

                string command = $"UPDATE users SET profileimagestime = CAST(@time AS BIGINT) WHERE id = CAST(@user_id AS INTEGER);";

            try
            {
                await DB.ExecuteCommand(
                command,
                new[] { "user_id", "time" },
                new[] { ID.ToString(), DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString() });
                command = $"UPDATE users SET profileimage = CAST(@pfp_id AS INTEGER) WHERE id = CAST(@user_id AS INTEGER);";
                await DB.ExecuteCommand(
                command,
                new[] { "user_id", "pfp_id" },
                new[] { ID.ToString(), PFPID.ToString() });
                command = $"UPDATE users SET profileimages = array_append(profileimages, CAST(@pfp_id AS INTEGER)) WHERE id = CAST(@user_id AS INTEGER);";
                await DB.ExecuteCommand(
                command,
                new[] { "user_id", "pfp_id" },
                new[] { ID.ToString(), PFPID.ToString() });

                var time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString();
                command = $"UPDATE users SET profileimagestimestamps = COALESCE(profileimagestimestamps, '[]'::jsonb) || jsonb_build_object('pfpid', CAST(@pfp_id AS INTEGER), 'timestamp', CAST(@time AS BIGINT)) WHERE id = CAST(@user_id AS INTEGER);";
                await DB.ExecuteCommand(
                command,
                new[] { "user_id", "pfp_id", "time" },
                new[] { ID.ToString(), PFPID.ToString(), time });

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public async Task<int> IsPFPInUse(int userID, int PFPID)
        {
            var result = "";
            string[] variables =
            {
                "id"
            };

            string[] values =
            {
                userID.ToString()
            };

            string command = $"SELECT profileimage FROM users WHERE id = @id";

            try
            {
                result = await DB.ExecuteCommandWithReturn(
                command,
                new[] { "id" },
                new[] { userID.ToString() });

                var pfp = int.Parse(result);
                if (pfp == PFPID)
                {
                    // though it will be more complex
                    return 1;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return 0;
            }
            return 0;
        }

        public async Task<string> GetPFPField(int PFPID, string field)
        {
            var result = "";
            string[] variables =
            {
                "id",
                field
            };

            string[] values =
            {
                PFPID.ToString(),
                field
            };

            string command = $"SELECT {field} FROM ProfileImagesTable WHERE id = CAST(@id AS INTEGER);";

            try
            {
                result = await DB.ExecuteCommandWithReturn(
                command,
                new[] { "id", field },
                new[] { PFPID.ToString(), field });
                return result;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return "";
            }

            return "";
        }

        public async Task<bool> IsPFPImageValid(int PFPID)
        {
            var result = "";
            string[] variables =
            {
                "id"
            };

            string[] values =
            {
                PFPID.ToString()
            };

            string command = $"SELECT * FROM ProfileImagesTable WHERE id = CAST(@id AS INTEGER);";

            try
            {
                result = await DB.ExecuteCommandWithReturn(
                command,
                new[] { "id"},
                new[] { PFPID.ToString() } );
                if (!String.IsNullOrEmpty(result))
                {
                    return true;
                }
                return false;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return false;
            }

            return false;
        }

        public async Task<bool> DidPreviousPFPsExist(int userID)
        {
            var result = "";
            string[] variables =
            {
                "id"
            };

            string[] values =
            {
                userID.ToString()
            };

            string command = "SELECT profileimagestimestamps FROM users WHERE id = @id;";

            try
            {
                result = await DB.ExecuteCommandWithReturn(command, variables, values);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            try
            {
                result = result.Trim('{', '}');
                if (String.IsNullOrEmpty(result))
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception v)
            {
                return false;
            }
            return true;
        }


        public async Task LogPFPWithTimeStamp(int userID, long UnixTime)
        {
            var validuser = await U.Value.GetUsername(userID);
            if (!String.IsNullOrEmpty(validuser))
            {
                int getpfp = await GetCurrentlyUsedPFP(userID);
                string[] variables =
                {
                    "id"
                };

                string[] values =
                {
                    userID.ToString()
                };

                var entry = new
                {
                    timestamp = UnixTime,
                    pfpid = getpfp
                };
                string json = JsonSerializer.Serialize(entry);

                string command = "UPDATE users SET profileimagestimestamps = profileimagestimestamps || CAST(@json AS jsonb) WHERE id = CAST(@id AS INTEGER);";

                try
                {
                    command = "UPDATE users SET profileimagestimestamps = profileimagestimestamps || CAST(@json AS jsonb) WHERE id = CAST(@id AS INTEGER);";
                    await DB.ExecuteCommandWithJson(command, variables, values, json, "json");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            }
        }

        public async Task<int> GetCurrentUserPFPState(int userID, long UnixTime)
        {
            var result = "";
            string[] variables =
            {
                "id"
            };

            string[] values =
            {
                userID.ToString()
            };

            var pfpid = await GetCurrentlyUsedPFP(userID);
            var currentime = await GetCurrentlyUsedPFPTime(userID);

            string command = $"SELECT * FROM ProfileImagesTable WHERE id = CAST(@id AS INTEGER);";

            try
            {
                command = $"SELECT deleted FROM ProfileImagesTable WHERE id = CAST(@id AS INTEGER);";
                result = await DB.ExecuteCommandWithReturn(
                command,
                new[] { "id" },
                new[] { pfpid.ToString() });
                // readd later maybe
                /*if (String.IsNullOrEmpty(result))
                {
                    return 3;
                }
                else */if (result == "true")
                {
                    return 2;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return 3;
            }

            try
            {
                command = $"SELECT profileimagestimestamps FROM users WHERE id = CAST(@id AS INTEGER);";
                result = await DB.ExecuteCommandWithReturn(
                command,
                new[] { "id" },
                new[] { userID.ToString() });

                if (string.IsNullOrWhiteSpace(result))
                {
                    return 1;
                }

                using JsonDocument doc = JsonDocument.Parse(result);
                JsonElement root = doc.RootElement;
                JsonElement timestampjson = new JsonElement();
                JsonElement pfpid2json = new JsonElement();
                if (root.ValueKind == JsonValueKind.Array)
                {
                    for (int i = 0; i < root.GetArrayLength(); i++)
                    {
                        JsonElement entry = root[i];
                        timestampjson = entry.GetProperty("timestamp");
                        pfpid2json = entry.GetProperty("pfpid");
                        break;

                    }
                }

                if (UnixTime < long.Parse(timestampjson.GetInt64().ToString()))
                {
                    return 1;
                }
                if (currentime == long.Parse(timestampjson.GetInt64().ToString()))
                {
                    return 4;
                }
                else
                {
                    return 1;
                }

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return 4;
            }

            return 4;
        }

        public async Task<string> UserPFPConfirmXML(int id, string uid)
        {
            var validuser = await U.Value.GetUsername(id);
            if (!String.IsNullOrEmpty(validuser))
            {
                var PFPID = await GetCurrentlyUsedPFP(id);
                var pfpdate = await GetPFPField(PFPID, "created_at");


                string xml =
                $"<profile>" +
                    $"<uid>{uid}</uid>" +
                    $"<currentprofileimageid>{PFPID}</currentprofileimageid>" +
                    $"<updatedat>{pfpdate}</updatedat>" +
                $"</profile>";
                return xml;
            }
            else
            {
                return "";
            }
        }

        public async Task<string> GeneratePFPInfoXML(int PFPID)
        {
            bool validpfp = await IsPFPImageValid(PFPID);
                if (validpfp)
                {
                    var profileimageurl = await GetPFPField(PFPID, "ImagePath");
                    var contenttype = await _httpService.GetContentTypeFromUrl(C.ReadConfigValue("Assets:PFPPICServerUrl") + profileimageurl);
                    var contentsize = await _httpService.GetContentSizeFromUrl(C.ReadConfigValue("Assets:PFPPICServerUrl") + profileimageurl);
                    var pfpdate = await GetPFPField(PFPID, "created_at");
                    if (String.IsNullOrEmpty(profileimageurl))
                    {
                        profileimageurl = C.ReadConfigValue("Assets:DefaultPFPPictureLocation");
                    }

                    string xml =
                    $"<profileimagelist>" +
                        $"<profileimageid>{PFPID}</profileimageid>" +
                        $"<profileimageurl>{profileimageurl}</profileimageurl>" +
                        $"<contenttype>{contenttype}</contenttype>" +
                        $"<hosturl>{C.ReadConfigValue("Assets:PFPPICServerUrl")}</hosturl>" +
                        $"<filesize>{contentsize}</filesize>" +
                        $"<createdat>{pfpdate}</createdat>" +
                    $"</profileimagelist>";
                    return xml;
                }
                else
                {
                    return "";
                }
        }

        public async Task<string> GeneratePFPHistoryXML(int userID, int PFPID)
        {
            var validuser = await U.Value.GetUsername(userID);
            bool validpfp = await IsPFPImageValid(PFPID);
            if (!String.IsNullOrEmpty(validuser))
            {
                if (validpfp)
                {
                    var profileimageurl = await GetPFPField(PFPID, "ImagePath");
                    if (!profileimageurl.Contains(C.ReadConfigValue("Assets:PFPPICServerUrl")))
                    {
                        profileimageurl = C.ReadConfigValue("Assets:PFPPICServerUrl") + profileimageurl;
                    }
                    var represent = await IsPFPInUse(userID, PFPID);
                    if (String.IsNullOrEmpty(profileimageurl))
                    {
                        profileimageurl = C.ReadConfigValue("Assets:PFPPICServerUrl") + C.ReadConfigValue("Assets:DefaultPFPPictureLocation");
                    }
                    if (represent < 0)
                    {
                        represent = 0;
                    }

                    string xml =
                    $"<profileimagelist>" +
                        $"<profileimageid>{PFPID}</profileimageid>" +
                        $"<profileimageurl>{profileimageurl}</profileimageurl>" +
                        $"<represent>{represent.ToString()}</represent>" +
                    $"</profileimagelist>";
                    return xml;
                }
                else
                {
                    return "";
                }
            }
            else
            {
                return "User Doesnt Exist.";
            }
            return "";
        }

        public async Task<string> IsValidImage(IFormFile postedFile)
        {
            int ImageMinimumBytes = 512;
            //-------------------------------------------
            //  Check the image mime types
            //-------------------------------------------
            /*if (postedFile.ContentType.ToLower() != "image/jpg" &&
                        postedFile.ContentType.ToLower() != "image/jpeg" &&
                        postedFile.ContentType.ToLower() != "image/pjpeg" &&
                        postedFile.ContentType.ToLower() != "image/gif" &&
                        postedFile.ContentType.ToLower() != "image/x-png" &&
                        postedFile.ContentType.ToLower() != "image/png")
            {
                return "Invalid Image Type";
            }*/

            //-------------------------------------------
            //  Check the image extension
            //-------------------------------------------
            /*if (Path.GetExtension(postedFile.FileName).ToLower() != ".jpg"
                && Path.GetExtension(postedFile.FileName).ToLower() != ".png"
                && Path.GetExtension(postedFile.FileName).ToLower() != ".gif"
                && Path.GetExtension(postedFile.FileName).ToLower() != ".jpeg")
            {
                return "Invalid Image Extension";
            }*/

            //-------------------------------------------
            //  Attempt to read the file and check the first bytes
            //-------------------------------------------
            try
            {
                if (!postedFile.OpenReadStream().CanRead)
                {
                    return "Invalid Image.";
                }
                //------------------------------------------
                //check whether the image size exceeding the limit or not
                //------------------------------------------ 
                if (postedFile.Length < ImageMinimumBytes)
                {
                    return "Image is too small.";
                }

                /*byte[] buffer = new byte[ImageMinimumBytes];
                postedFile.OpenReadStream().Read(buffer, 0, ImageMinimumBytes);
                string content = System.Text.Encoding.UTF8.GetString(buffer);
                if (Regex.IsMatch(content, @"<script|<html|<head|<title|<body|<pre|<table|<a\s+href|<img|<plaintext|<cross\-domain\-policy",
                    RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Multiline))
                {
                    return false;
                }*/
            }
            catch (Exception)
            {
                return "invalid Image.";
            }

            //-------------------------------------------
            //  Try to instantiate new Bitmap, if .NET will throw exception
            //  we can assume that it's not a valid image
            //-------------------------------------------

            try
            {
                using (var bitmap = new System.Drawing.Bitmap(postedFile.OpenReadStream()))
                {
                    if (bitmap.Height > 1024)
                    {
                        return "Image Is too big.";
                    }
                    if (bitmap.Width > 1024)
                    {
                        return "Image Is too big.";
                    }
                }
            }
            catch (Exception)
            {
                return "invalid Image.";
            }
            finally
            {
                postedFile.OpenReadStream().Position = 0;
            }

            return "";
        }

        public string ReadOffFilename(string path)
        {
            // i suppose its meant to create a file at that directory but thats a very bad idea security wise.
            // the dude who though of this is a genius
            int count = path.Length - path.Replace("/", "").Length;
            // we need to convert to char array and then iterate until all / mentions to get the filename
            char[] chars = path.ToCharArray(0, path.Length);
            string iterated = "";
            foreach (char character in chars)
            {
                int mentioncount = path.Length;
                if (mentioncount == path.Length)
                {
                    iterated = iterated + character;
                }
                if (character == '/')
                {
                    mentioncount++;
                }
            }
            return iterated;
        }
    }
}
