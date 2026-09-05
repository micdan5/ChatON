using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Webserver.Backend
{
    public class Buddies
    {
        Database D = new Database();
        Users U = new Users();
        ProfileImages P = new ProfileImages();
        public async Task<int[]> GetBuddies(int ID)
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

                string command = "SELECT buddies FROM users WHERE id = CAST(@id AS INTEGER);";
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
                    return new int[] {0};
                }
                return new int[] { 1 };
            }
            return new int[] { 2 };
        }

        public async Task<int[]> GetusersFromField(string value)
        {
            if (!String.IsNullOrEmpty(value))
            {

                string[] variables =
                {
                "value"
                };

                string[] values =
                {
                value
                };
                // shall i limit the match to only one user?
                string command = "SELECT id FROM users WHERE email = @value::text OR phonenumber = @value::text;";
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

        public async void AddBuddy(int User, int SomeoneElse)
        {
            var validuser = await U.GetUsername(User);
            var validuser2 = await U.GetUsername(SomeoneElse);
            if (!String.IsNullOrEmpty(validuser))
            {
                if (!String.IsNullOrEmpty(validuser2))
                {

                    string[] variables =
                    {
                        "id",
                        "buddy"
                    };

                    string[] values =
                    {
                        User.ToString(),
                        SomeoneElse.ToString()
                    };

                    string command = "UPDATE users SET buddies = array_append(buddies, 'CAST(@buddy AS INTEGER)') WHERE id = CAST(@id AS INTEGER);";

                    try
                    {

                        await D.ExecuteCommand(command, variables, values);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e);
                    }
                }
            }
        }

        public async void RemoveBuddy(int User, int SomeoneElse)
        {
            var validuser = await U.GetUsername(User);
            var validuser2 = await U.GetUsername(SomeoneElse);
            if (!String.IsNullOrEmpty(validuser))
            {
                if (!String.IsNullOrEmpty(validuser2))
                {

                    string[] variables =
                    {
                        "id",
                        "buddy"
                    };

                    string[] values =
                    {
                        User.ToString(),
                        SomeoneElse.ToString()
                    };

                    string command = "UPDATE users SET buddies = array_remove(buddies, 'CAST(@buddy AS INTEGER)') WHERE id = CAST(@id AS INTEGER);";

                    try
                    {

                        await D.ExecuteCommand(command, variables, values);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e);
                    }
                }
            }
        }

        public string IfEmpty(string st, string replacement)
        {
            if (String.IsNullOrEmpty(st))
            {
                return replacement;
            }
            return st;
        }

        public async Task<string> GenerateUserInfoXML(int ID, int Buddy)
        {
            var validuser = await U.GetUsername(ID);
            if (!String.IsNullOrEmpty(validuser))
            {
                long newTimestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                var deleted = await U.GetNeededFieldOfUser(Buddy, "deleted");
                var blind = await U.GetNeededFieldOfUser(Buddy, "blind");
                var showph = await U.GetNeededFieldOfUser(Buddy, "showphonenumber");
                var blocked = await IsThatBuddyBlocked(ID, Buddy);
                var email = await U.GetEmail(Buddy);
                var birthday = await U.GetNeededFieldOfUser(Buddy, "birthday");
                var status = await U.GetNeededFieldOfUser(Buddy, "status");
                var sa = await U.GetNeededFieldOfUser(Buddy, "uuid");
                var ph = await U.GetNeededFieldOfUser(Buddy, "phonenumber");
                var name = await U.GetUsername(Buddy);
                int imgstatus = await P.GetCurrentUserPFPState(ID, newTimestamp);
                if (String.IsNullOrEmpty(deleted))
                {
                    deleted = "false";
                }
                if (String.IsNullOrEmpty(blind))
                {
                    blind = "false";
                }
                if (String.IsNullOrEmpty(showph))
                {
                    showph = "false";
                }
                if (String.IsNullOrEmpty(blocked.ToString()))
                {
                    blocked = false;
                }
                if (String.IsNullOrEmpty(birthday))
                {
                    birthday = "0000-00-00";
                }
                if (String.IsNullOrEmpty(imgstatus.ToString()))
                {
                    imgstatus = 1;
                }
                if (String.IsNullOrEmpty(sa))
                {
                    sa = "sa_" + name;
                }
                if (String.IsNullOrEmpty(ph))
                {
                    ph = "+15550000000";
                }

                string xml =
                $"<buddy " +
                    $"sainfo=\"{sa ?? "sa_" + name}\" " +
                    $"orgname=\"{name}\" " +
                    $"name=\"{name}\" " +
                    $"orgnum=\"{ph ?? "+15550000000"}\" " +
                    $"status=\"{status}\" " +
                    $"birthday=\"{birthday ?? "0000-00-00"}\" " +
                    $"email=\"{email}\" " +
                    $"samsungemail=\"{email}\" " +
                    $"imgstatus=\"{imgstatus}\" " +
                    $"msisdns=\"{ph}\" " +
                    $"group=\"\" " +
                    $"blocked=\"{blocked.ToString() ?? "false"}\" " +
                    $"showphonenumber=\"{showph ?? "false"}\" " +
                    $"isblind=\"{blind ?? "false"}\" " +
                    $"deleted=\"{deleted ?? "false"}\">" +
                    $"{ph ?? "+15550000000"}" +
                $"</buddy>";
                return xml;
            }
            else
            {
                return "User Doesnt Exist.";
            }
            return "";
        }

        public async Task<string> GenerateUserInfoXMLV2(int ID, int Buddy)
        {
            var validuser = await U.GetUsername(ID);
            if (!String.IsNullOrEmpty(validuser))
            {
                long newTimestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                var deleted = await U.GetNeededFieldOfUser(Buddy, "deleted");
                var blind = await U.GetNeededFieldOfUser(Buddy, "blind");
                var showph = await U.GetNeededFieldOfUser(Buddy, "showphonenumber");
                var blocked = await IsThatBuddyBlocked(ID, Buddy);
                var email = await U.GetEmail(Buddy);
                var birthday = await U.GetNeededFieldOfUser(Buddy, "birthday");
                var status = await U.GetNeededFieldOfUser(Buddy, "status");
                var ph = await U.GetNeededFieldOfUser(Buddy, "phonenumber");
                var name = await U.GetUsername(Buddy);
                int imgstatus = await P.GetCurrentUserPFPState(ID, newTimestamp);
                if (String.IsNullOrEmpty(deleted))
                {
                    deleted = "false";
                }
                if (String.IsNullOrEmpty(blind))
                {
                    blind = "false";
                }
                if (String.IsNullOrEmpty(showph))
                {
                    showph = "false";
                }
                if (String.IsNullOrEmpty(blocked.ToString()))
                {
                    blocked = false;
                }
                if (String.IsNullOrEmpty(imgstatus.ToString()))
                {
                    imgstatus = 1;
                }
                if (String.IsNullOrEmpty(birthday))
                {
                    birthday = "0000-00-00";
                }

                if (String.IsNullOrEmpty(ph))
                {
                    ph = "+1" + Buddy.ToString();
                }

                string xml =
                $"<buddy " +
                    $"name=\"{name}\" " +
                    $"samsungemail=\"{email}\" " +
                    $"status=\"{status}\" " +
                    $"birthday=\"{birthday ?? "0000-00-00"}\" " +
                    $"imgstatus=\"{imgstatus}\" " +
                    $"blocked=\"{blocked.ToString() ?? "false"}\" " +
                    $"isblind=\"{blind ?? "false"}\">" +
                    $"{ph ?? Buddy.ToString()}" +
                $"</buddy>";
                return xml;
            }
            else
            {
                return "User Doesnt Exist.";
            }
            return "";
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

            string command = "SELECT id FROM timestampBuddy WHERE user_id = @user_id;";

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

        public async Task LogBuddiesWithTimeStamp(int ID, long UnixTime)
        {
            var validuser = await U.GetUsername(ID);
            if (!String.IsNullOrEmpty(validuser))
            {
                int[] buddies = await GetBuddies(ID);
                string converted = string.Join(", ", buddies);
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
                    buddies = await GetBuddies(ID)
                };
                string json = JsonSerializer.Serialize(entry);

                string command = "UPDATE timestampBuddy SET buddieswithtimestamp = buddieswithtimestamp || CAST(@json AS jsonb) WHERE user_id = CAST(@user_id AS INTEGER);";

                    try
                    {
                        if (!await UserTimeStampLogsExist(ID))
                        {
                        // babys first time on chaton, huh?
                            command = "INSERT INTO timestampBuddy (user_id) VALUES (CAST(@user_id AS INT))";
                            await D.ExecuteCommand(command, variables, values);
                    }
                    command = "UPDATE timestampBuddy SET buddieswithtimestamp = buddieswithtimestamp || CAST(@json AS jsonb) WHERE user_id = CAST(@user_id AS INTEGER);";
                    await D.ExecuteCommandWithJson(command, variables, values, json, "json");
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e);
                    }
            }
        }

        public async void AddBuddyToGroup(int UserID, int SomeoneElse, string GroupName)
        {
            var validuser = await U.GetUsername(UserID);
            var validuser2 = await U.GetUsername(SomeoneElse);
            if (!String.IsNullOrEmpty(validuser))
            {
                if (!String.IsNullOrEmpty(validuser2))
                {


                    string result = "";
                    string command = "SELECT buddygroups FROM users WHERE id = @id";


                    try
                    {
                        await RemoveFromGroup(UserID, SomeoneElse);
                        command = "UPDATE users SET buddygroups = jsonb_set(buddygroups, ARRAY[@groupname], COALESCE(buddygroups -> @groupname, '[]'::jsonb) || to_jsonb(@buddy::integer), true WHERE id = @id;";
                        result = await D.ExecuteCommandWithReturn(
                        command,
                        new[] { "buddy", "groupname", "id" },
                        new[] { SomeoneElse.ToString(), GroupName, UserID.ToString() });
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e);
                    }
                }
            }
        }

        public async Task RemoveFromGroup(int UserID, int SomeoneElse)
        {
            var validuser = await U.GetUsername(UserID);
            var validuser2 = await U.GetUsername(SomeoneElse);
            if (!String.IsNullOrEmpty(validuser))
            {
                if (!String.IsNullOrEmpty(validuser2))
                {

                    string result = "";
                    string command = "SELECT buddygroups FROM users WHERE id = @id";

                    try
                    {
                        command = "UPDATE users SET buddygroups = (SELECT jsonb_object_agg(key, COALESCE((SELECT jsonb_agg(value) FROM jsonb_array_elements(val) AS value WHERE value <> to_jsonb(@buddy::integer)), '[]'::jsonb)) FROM jsonb_each(buddygroups) AS groups(key, val)) WHERE id = @id;";
                        result = await D.ExecuteCommandWithReturn(
                        command,
                        new[] { "buddy", "id" },
                        new[] { SomeoneElse.ToString(), UserID.ToString() });
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e);
                    }
                }
            }
        }

        public async Task<string> GetWhichGoupBuddyIsIn(int UserID, int SomeoneElse)
        {
            var validuser = await U.GetUsername(UserID);
            var validuser2 = await U.GetUsername(SomeoneElse);
            if (!String.IsNullOrEmpty(validuser))
            {
                if (!String.IsNullOrEmpty(validuser2))
                {

                    string result = "";
                    string command = "SELECT buddygroups FROM users WHERE id = @id";

                    try
                    {
                        command = "SELECT key FROM users, jsonb_each(buddygroups) AS groups(key, value) WHERE id = @id AND value @> to_jsonb(ARRAY[@buddy]);";
                        result = await D.ExecuteCommandWithReturn(
                        command,
                        new[] { "buddy", "id" },
                        new[] { SomeoneElse.ToString(), UserID.ToString() });
                        return result;
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e);
                        return "";
                    }
                }
                return "";
            }
            return "";
        }

        public async Task<string> GenerateBuddyGroupXML(int userID, int Buddy)
        {
            var validuser = await U.GetUsername(userID);
            // too lazy to check if b v cuz it will get iterated anyways
            if (!String.IsNullOrEmpty(validuser))
            {
                var group = await GetWhichGoupBuddyIsIn(userID, Buddy);
                // update to be phone number later maybe
                var ph = Buddy;
                if (String.IsNullOrEmpty(group))
                {
                    return "";
                }

                string xml =
                $"<group " +
                    $"group=\"{group}\" " +
                    $"phone=\"{ph}\" " +
                    $"{ph}" +
                $"</group>";
                return xml;
            }
            else
            {
                return "User Doesnt Exist.";
            }
        }

        public async Task<bool> DidBuddiesChange(int ID, long UnixTime)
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

                string command = "SELECT buddieswithtimestamp FROM timestampBuddy WHERE user_id = @user_id;";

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

                    int[] currentBuddies = await GetBuddies(ID);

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

        public async Task<bool> IsThatBuddyBlocked(int You, int Buddy)
        {
            string[] variables =
                    {
                        "id",
                        "buddy"
                    };

            string[] values =
            {
                        You.ToString(),
                        Buddy.ToString()
                    };

            string command = "SELECT blocked FROM users WHERE id = CAST(@id AS INTEGER)";
            try
            {

                string returned = await D.ExecuteCommandWithReturn(command, variables, values);
                string[] converted = returned.Split(' ', ',');
                int[] convertedint = Array.ConvertAll(converted, int.Parse);
                for (int i = 0; i < convertedint.Length; i++)
                {
                    if (convertedint[i] == Buddy)
                    {
                        return true;
                    }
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
    }
}
