using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Webserver.Backend
{
    public class Chats
    {
        Database D = new Database();
        Users U = new Users();

        public async Task<int[]> GetChats(int ID)
        {
            string validuser = await U.GetUsername(ID);
            if (!String.IsNullOrEmpty(validuser))
            {

                string[] variables =
                {
                "id"
                };

                string[] values =
                {
                ID.ToString()
                };

                string command = "SELECT chats FROM users WHERE id = CAST(@id AS INTEGER);";
                Console.WriteLine(command);

                try
                {

                    string returned = await D.ExecuteCommandWithReturn(command, variables, values);
                    Console.WriteLine(returned);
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
                    Console.WriteLine(command);
                    return new int[] { 0 };
                }
                return new int[] { 1 };
            }
            return new int[] { 2 };
        }

        public async Task<string> GetChatField(int ChatID, string field)
        {
            var result = "";
            string[] variables =
            {
                "id",
                field
            };

            string[] values =
            {
                ChatID.ToString(),
                field
            };

            string command = $"SELECT {field} FROM chats WHERE id = CAST(@id AS INTEGER);";

            try
            {
                result = await D.ExecuteCommandWithReturn(
                command,
                new[] { "id", field },
                new[] { ChatID.ToString(), field });
                return result;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return "";
            }

            return "";
        }

        public async Task<string> GenerateGroupPushXML(int ID, int chatID)
        {
            var validuser = await U.GetUsername(ID);
            bool validchat = await ValidateChat(ID);
            if (!String.IsNullOrEmpty(validuser))
            {
                if (validchat == false)
                {
                    // i could
                    var sessionid = await GetChatField(chatID, "sessionid");
                    string pushtype = CheckIfChatShouldntReceive(ID, chatID).ToString();

                    if (String.IsNullOrEmpty(sessionid))
                    {
                        return "";
                    }
                    if (pushtype == "false")
                    {
                        pushtype = "0";
                    }
                    else if (pushtype == "true")
                    {
                        pushtype = "1";
                    }
                    else
                    {
                        pushtype = "0";
                    }


                        string xml =
                        $"<pushlist " +
                            $"sessionid=\"{sessionid}\" " +
                            $"pushtype=\"{pushtype}\"" +
                        $"/>";
                    return xml;
                }
                else
                {
                    return "User Doesnt Exist.";
                }
                return "";
            }
            return "";
        }

        public async Task<string> GenerateChatInfoXML(int ID, int chatID)
        {
            var validuser = await U.GetUsername(ID);
            bool validchat = await ValidateChat(ID);
            if (!String.IsNullOrEmpty(validuser))
            {
                if (validchat == false)
                {
                    var sessionid = await GetChatField(chatID, "sessionid");
                    var chattype = await GetChatField(chatID, "chattype");
                    var port = await GetChatField(chatID, "port");
                    var ip = await GetChatField(chatID, "ip");
                    var oldsessionid = await GetChatField(chatID, "oldsessionid");
                    var createtime = await GetChatField(chatID, "createtime");
                    if (String.IsNullOrEmpty(sessionid))
                    {
                        sessionid = "";
                    }
                    if (String.IsNullOrEmpty(chattype))
                    {
                        chattype = "1";
                    }
                    if (String.IsNullOrEmpty(port))
                    {
                        port = "64989";
                    }
                    if (String.IsNullOrEmpty(ip))
                    {
                        ip = "127.0.0.1";
                    }
                    if (String.IsNullOrEmpty(oldsessionid))
                    {
                        oldsessionid = sessionid;
                    }
                    if (String.IsNullOrEmpty(createtime))
                    {
                        createtime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString();
                    }
                    

                    string xml =
                    $"<chatroominfodetail " +
                        $"sessionid=\"{sessionid}\" " +
                        $"chattype=\"{chattype}\" " +
                        $"port=\"{port}\" " +
                        $"ip=\"{ip}\" " +
                        $"[oldsessionid=\"{oldsessionid}\"] " +
                        $"[createtime=\"{createtime}\"]>" +
                        // insert members info later
                    $"</chatroominfodetail>";
                    return xml;
                }
                else
                {
                    return "User Doesnt Exist.";
                }
                return "";
            }
            return "";
        }

        public async Task<bool> ValidateChat(int chatID)
        {
            var result = "";
            string[] variables =
            {
                "id"
            };

            string[] values =
            {
                chatID.ToString()
            };
            // perhaps the best way
            string command = "SELECT sessionid FROM chats WHERE id = @id;";

            try
            {
                result = await D.ExecuteCommandWithReturn(command, variables, values);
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
        public async Task<bool> UserTimeStampLogsExist(int ID)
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

            string command = "SELECT id FROM timestampchats WHERE user_id = @user_id;";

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
            catch (Exception v)
            {
                // yeah, gl
                return false;
            }
            return false;
        }

        public async Task<bool> CheckIfChatShouldntReceive(int userID, int chatID)
        {
            var result = "";
            string[] variables =
            {
                "user_id"
            };

            string[] values =
            {
                userID.ToString()
            };

            string command = "SELECT chatsesidwithblockednotifications FROM users WHERE id = @user_id;";

            try
            {
                result = await D.ExecuteCommandWithReturn(command, variables, values);
                string[] converted = result.Split(' ', ',');
                int[] convertedint = Array.ConvertAll(converted, int.Parse);
                for (int i = 0; i < convertedint.Length; i++)
                {
                    if (convertedint[i] == chatID)
                    {
                        return true;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return false;
        }

        public async Task RemoveTurnOffChatNotifications(int userID, int chatid)
        {
            var validuser = await U.GetUsername(userID);
            if (!String.IsNullOrEmpty(validuser))
            {
                string[] variables =
                {
                    "user_id",
                    "chat"
                };

                string[] values =
                {
                    userID.ToString(),
                    chatid.ToString()
                };

                string command = "UPDATE users SET chatsesidwithblockednotifications = array_remove(chatsesidwithblockednotifications, @chat) WHERE id = CAST(@id AS INTEGER);";

                try
                {
                    command = "UPDATE users SET chatsesidwithblockednotifications = array_remove(chatsesidwithblockednotifications, @chat) WHERE id = CAST(@id AS INTEGER);";
                    await D.ExecuteCommand(command, variables, values);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            }
        }

        public async Task TurnOffChatNotifications(int userID, int chatid)
        {
            var validuser = await U.GetUsername(userID);
            if (!String.IsNullOrEmpty(validuser))
            {
                string[] variables =
                {
                    "user_id",
                    "chat"
                };

                string[] values =
                {
                    userID.ToString(),
                    chatid.ToString()
                };

                string command = "UPDATE users SET chatsesidwithblockednotifications = array_append(chatsesidwithblockednotifications, @chat) WHERE id = CAST(@id AS INTEGER);";

                try
                {
                    command = "UPDATE users SET chatsesidwithblockednotifications = array_append(chatsesidwithblockednotifications, @chat) WHERE id = CAST(@id AS INTEGER);";
                    await D.ExecuteCommand(command, variables, values);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            }
        }

        public async Task LogChatsWithTimeStamp(int ID, long UnixTime)
        {
            var validuser = await U.GetUsername(ID);
            if (!String.IsNullOrEmpty(validuser))
            {
                int[] chats = await GetChats(ID);
                string converted = string.Join(", ", chats);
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
                    chats = await GetChats(ID)
                };
                string json = JsonSerializer.Serialize(entry);

                string command = "UPDATE timestampchats SET chatswithtimestamp = chatswithtimestamp || CAST(@json AS jsonb) WHERE user_id = CAST(@user_id AS INTEGER);";

                try
                {
                    if (!await UserTimeStampLogsExist(ID))
                    {
                        // babys first time on chaton, huh?
                        command = "INSERT INTO timestampchats (user_id) VALUES (CAST(@user_id AS INT))";
                        await D.ExecuteCommand(command, variables, values);
                    }
                    command = "UPDATE timestampchats SET chatswithtimestamp = chatswithtimestamp || CAST(@json AS jsonb) WHERE user_id = CAST(@user_id AS INTEGER);";
                    await D.ExecuteCommandWithJson(command, variables, values, json, "json");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            }
        }
        public async Task<bool> DidChatsChange(int ID, long UnixTime)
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

                string command = "SELECT chatswithtimestamp FROM timestampchats WHERE user_id = @user_id;";

                try
                {
                    string returned = await D.ExecuteCommandWithReturn(command, variables, values);

                    if (String.IsNullOrEmpty(returned) || returned == "{}" || returned == "[]")
                    {
                        return true;
                    }

                    int[] beforeBuddies = new int[] { };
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
                                JsonElement buddiesEl = entry.GetProperty("buddies");
                                JsonElement[] buddiesArr = buddiesEl.EnumerateArray().ToArray();
                                beforeBuddies = new int[buddiesArr.Length];
                                for (int j = 0; j < buddiesArr.Length; j++)
                                {
                                    beforeBuddies[j] = buddiesArr[j].GetInt32();
                                }
                                found = true;
                                break;
                            }
                        }
                    }

                    if (!found)
                    {
                        return true;
                    }

                    int[] currentBuddies = await GetChats(ID);

                    string beforeStr = String.Join(",", beforeBuddies);
                    string currentStr = String.Join(",", currentBuddies);

                    if (beforeStr != currentStr)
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
    }
}
