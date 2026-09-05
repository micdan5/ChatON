using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Webserver.Backend
{
    public class Memos
    {
        Database D = new Database();
        Users U = new Users();
        ProfileImages P = new ProfileImages();

        public async Task<string> GetUserCurrentMemo(int ID)
        {
            var result = "";
            string[] variables =
            {
                "id"
            };

            string[] values =
            {
                ID.ToString()
            };

            string command = "SELECT memo FROM users WHERE id = CAST(@id AS INTEGER);";

            try
            {
                result = await D.ExecuteCommandWithReturn(command, variables, values);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            if (String.IsNullOrEmpty(result))
            {
                return "";
            }
            else
            {
                return result;
            }
            return "";
        }

        public async Task<long> GetUserCurrentMemoTime(int ID)
        {
            var result = "";
            string[] variables =
            {
                "id"
            };

            string[] values =
            {
                ID.ToString()
            };

            string command = "SELECT memotime FROM users WHERE id = CAST(@id AS INTEGER);";

            try
            {
                result = await D.ExecuteCommandWithReturn(command, variables, values);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            if (String.IsNullOrEmpty(result))
            {
                return 0;
            }
            else
            {
                return long.Parse(result);
            }
            return 0;
        }

        public async Task AddNewMemo(int userID, string memo)
        {
            var validuser = await U.GetUsername(userID);
            if (!String.IsNullOrEmpty(validuser))
            {
                if (await UserMemoTimeStampLogsExist(userID))
                {
                    long TimeStamp = (long.Parse(await U.GetUserField(userID, "memotime")));
                    if (TimeStamp < 1000)
                    {
                        TimeStamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                    }
                    await LogMemosWithTimeStamp(userID, TimeStamp);
                }

                string command = "UPDATE users SET memo = @memo WHERE id = CAST(@id AS INTEGER);";

                try
                {
                    await D.ExecuteCommand(
                    command,
                    new[] { "id", "memo" },
                    new[] { userID.ToString(), memo });
                    command = "UPDATE users SET memotime = @memotime WHERE id = CAST(@id AS INTEGER);";
                    await D.ExecuteCommand(
                    command,
                    new[] { "id", "memotime" },
                    new[] { userID.ToString(), DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString() });



                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            }
        }

        public async Task<bool> UserMemoTimeStampLogsExist(int ID)
        {
            var result = "";
            string[] variables =
            {
                "user_id"
            };

            string[] values =
            {
                ID.ToString()
            };

            string command = "SELECT id FROM timestampmemos WHERE user_id = @user_id;";

            try
            {
                result = await D.ExecuteCommandWithReturn(command, variables, values);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            try
            {
                if (Int32.Parse(result) > 0)
                {
                    return true;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return false;
            }
            return false;
        }

        public async Task LogMemosWithTimeStamp(int ID, long UnixTime)
        {
            var validuser = await U.GetUsername(ID);
            if (!String.IsNullOrEmpty(validuser))
            {
                var memo = await GetUserCurrentMemo(ID);
                string[] variables =
                {
                    "user_id"
                };

                string[] values =
                {
                    ID.ToString()
                };

                var entry = new
                {
                    timestamp = UnixTime,
                    memo = await GetUserCurrentMemo(ID)
                };
                string json = JsonSerializer.Serialize(entry);

                string command = "UPDATE timestampmemos SET memowithtimestamp = memowithtimestamp || CAST(@json AS jsonb) WHERE user_id = CAST(@user_id AS INTEGER);";

                try
                {
                    if (!await UserMemoTimeStampLogsExist(ID))
                    {
                        command = "INSERT INTO timestampmemos (user_id) VALUES (CAST(@user_id AS INT))";
                        await D.ExecuteCommand(command, variables, values);
                    }
                    command = "UPDATE timestampmemos SET memowithtimestamp = memowithtimestamp || CAST(@json AS jsonb) WHERE user_id = CAST(@user_id AS INTEGER);";
                    await D.ExecuteCommandWithJson(command, variables, values, json, "json");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            }
        }
        public async Task<bool> DidMemosChange(int ID, long UnixTime)
        {
            var validuser = await U.GetUsername(ID);
            if (!String.IsNullOrEmpty(validuser))
            {
                string[] variables =
                {
                    "user_id"
                };

                string[] values =
                {
                    ID.ToString()
                };

                string command = "SELECT memowithtimestamp FROM timestampmemos WHERE user_id = @user_id;";

                try
                {
                    string returned = await D.ExecuteCommandWithReturn(command, variables, values);

                    if (String.IsNullOrEmpty(returned) || returned == "{}" || returned == "[]")
                    {
                        return true;
                    }

                    string beforememo = "";
                    bool found = false;

                    using JsonDocument doc = JsonDocument.Parse(returned);
                    JsonElement root = doc.RootElement;
                    if (root.ValueKind == JsonValueKind.Array)
                    {
                        for (int i = 0; i < root.GetArrayLength(); i++)
                        {
                            JsonElement entry = root[i];
                            if (entry.TryGetProperty("timestamp", out JsonElement tsEl)
                                && tsEl.ValueKind == JsonValueKind.Number
                                && tsEl.GetInt64() == UnixTime)
                            {
                                JsonElement memo = entry.GetProperty("memo");
                                beforememo = memo.GetString();


                            }
                        }
                    }


                    string currentmemo = await GetUserCurrentMemo(ID);

                    

                    if (currentmemo != beforememo)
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
            }
            return false;
        }

        public string Truncatet(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }
            var returnv = value.Length <= maxLength ? value : value.Substring(0, maxLength);
            return returnv;
        }

        public async Task<string> GenerateMemoXML(int userID, bool Truncate, long UnixTime, int maxlength = 140)
        {
            var validuser = await U.GetUsername(userID);
            if (!String.IsNullOrEmpty(validuser))
            {
                    var usercurrentpfp = int.Parse(await U.GetUserField(userID, "profileimage"));
                    var buddyname = validuser;
                    var timestamp = await GetUserCurrentMemoTime(userID);
                    var imgstatus = await P.GetCurrentUserPFPState(userID, UnixTime);
                    string memo = await GetUserCurrentMemo(userID);
                    if (Truncate)
                    {
                        memo = Truncatet(memo, maxlength);
                    }
                    if (usercurrentpfp < 1)
                    {
                        usercurrentpfp = 1;
                    }
                    if (String.IsNullOrEmpty(buddyname))
                    {
                        buddyname = "Buddy";
                    }
                    if (imgstatus < 0)
                    {
                        imgstatus = 3;
                    }
                    if (timestamp < 10000)
                    {
                        timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                    }
                    if (String.IsNullOrEmpty(memo))
                    {
                        memo = "";
                    }


                    string xml =
                    $"<memo " +
                        $"buddyid=\"{userID}\" " +
                        $"buddyname=\"{buddyname}\" " +
                        $"timestamp=\"{timestamp}\" " +
                        $"imgstatus=\"{imgstatus}\">" +
                        $"{memo}" +
                    $"</memo>";
                    return xml;
                }
                else
                {
                    return "User Doesnt Exist.";
                }
                return "";
        }
    }
}
