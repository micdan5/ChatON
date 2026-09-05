using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Webserver.Services;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Webserver.Backend
{

    public class Users
    {

        Database DB = new Database();
        Hasher H = new Hasher();
        Configuration C = new Configuration();
        Authentication A = new Authentication();
        readonly Lazy<ProfileImages> P = new(() => new ProfileImages());


        public int ID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public async Task<string> CreateUser(string Username, string password, string email = "", string pnumber = "")
        {

            // add checks
            Validator V = new Validator();
            if (V.ValidateString(Username) && V.ValidateString(password) && V.ValidateString(email) && V.ValidateString(pnumber))
            {
                return "Provided Values Were Not Valid. Ensure All Fields Are Valid.";
            }

            if (!V.IsValidEmail(email))
            {
                return "Email Not Valid";
            }

            /*if (await CheckUser(Username))
            {
                return "User with This Username Already Exists.";
            }*/
            if (!String.IsNullOrEmpty(email))
            {
                if (await GetIDByEmail(email) > 0)
                {
                    return "User with This Email Already Exists.";
                }
            }

            if (!String.IsNullOrEmpty(pnumber))
            {
                if (await GetIDByPhoneNumber(pnumber) > 0)
                {
                    return "User with This Phone Number Already Exists.";
                }
            }

            password = H.HashPass(password);

            // im confused, i dont want sql leak but can i optimize this somehow?
            string[] variables =
            {
                "username",
                "password",
                "email",
                "phonenumber"
            };

            string[] values =
            {
                Username,
                password,
                email,
                pnumber
            };

            string command = "INSERT INTO users (username, password, email, phonenumber) VALUES (@username, @password, @email, @phonenumber)";

            try
            {
                await DB.ExecuteCommand(command, variables, values);
                try
                {
                    var value = await GetUserID("username", Username);
                    if (value > 0)
                    {
                        await P.Value.AddProfileImage(value, C.ReadConfigValue("Assets:DefaultPFPPictureLocation"));
                        //await LogUserIn(Username, Password);
                        return "success" + value;
                    }
                    // idk if anything needs the id. 
                    return "An Unknown Error Occurred.";
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return "An Unknown Error Occurred.";
        }

        public async Task<bool> CheckUser(string Username)
        {
            var result = "";
            string[] variables =
            {
                "username"
            };

            string[] values =
            {
                Username
            };

            string command = "SELECT id FROM users WHERE username = @username;";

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
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception Ex)
            {
                return false;
            }
            return false;
        }

        public async Task<string> GetNeededFieldOfUser(int ID, string value)
        {
            var result = "";
            string[] variables =
            {
                "id",
                value
            };

            string[] values =
            {
                ID.ToString(),
                value
            };

            string command = $"SELECT {value} FROM users WHERE id = CAST(@id AS INTEGER);";

            try
            {
                result = await DB.ExecuteCommandWithReturn(
                command,
                new[] { "id", value },
                new[] { ID.ToString(), value });
                Console.WriteLine(result);
                return result;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                Console.WriteLine(result);
                return "";
            }
            
            return "";
        }
        public async Task<string> GetUserField(int userID, string value)
        {

            string command = $"SELECT {value} FROM users WHERE id = @id;";

            try
            {
                string result = await DB.ExecuteCommandWithReturn(
                command,
                new[] { "id", "value" },
                new[] { userID.ToString(), value });
                return result;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            
            return "";
        }

        public async Task UpdateUserField(int userID, string collumn, string value)
        {
            string command = $"UPDATE users SET {collumn} = @value WHERE id = @id;";
            if (collumn == "birthday")
            {
                command = $"UPDATE users SET {collumn} = @value::date WHERE id = @id;";
            }
            else
            {
                command = $"UPDATE users SET {collumn} = @value WHERE id = @id;";
            }

            try
            {
                await DB.ExecuteCommand(
                command,
                new[] { "id", "value" },
                new[] { userID.ToString(), value });
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }



        public async Task<int> GetUserID(string type, string value)
        {
            var result = "";
            string[] variables =
            {
                type
            };

            string[] values =
            {
                value
            };

            string command = $"SELECT id FROM users WHERE {type} = @fieldValue;";

            try
            {
                result = await DB.ExecuteCommandWithReturn(
                command,
                new[] { "fieldValue" },
                new[] { value });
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
            }
            catch (Exception ex)
            {
                // prolly an email
                var resulta = await GetIDByEmail(Username);
                return resulta;
            }
            return 0;
        }

        // hmm, not today
        public async Task<int> CheckIfFieldAlreadyExists(string field, string field2)
        {
            var result = "";
            string[] variables =
            {
                field
            };

            string[] values =
            {
                field
            };

            string command = "SELECT id FROM users WHERE" + field + "= @email;";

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
            }
            catch (Exception v)
            {
                // yeah, gl
                return 0;
            }
            return 0;
        }

        public async Task<string> GetUsername(int ID)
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

            string command = "SELECT username FROM users WHERE id = CAST(@id AS INTEGER);";

            try
            {
                result = await DB.ExecuteCommandWithReturn(command, variables, values);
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

        public async Task<int> GetIDByEmail(string email)
        {
            var result = "";
            string[] variables =
            {
                "email"
            };

            string[] values =
            {
                email
            };

            string command = "SELECT id FROM users WHERE email = @email;";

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
            }
            catch (Exception v)
            {
                // yeah, gl
                return 0;
            }
            return 0;
        }

        public async Task OverrideUsername(int ID, string username)
        {
            var result = "";
            string[] variables =
            {
                "id",
                "username"
            };

            string[] values =
            {
                ID.ToString(),
                username
            };

            string command = "UPDATE users SET username = @username WHERE id = CAST(@id AS INTEGER);";

            try
            {
                await DB.ExecuteCommand(command, variables, values);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public async Task<int> GetIDByPhoneNumber(string ph)
        {
            var result = "";
            string[] variables =
            {
                "phonenumber"
            };

            string[] values =
            {
                ph
            };

            string command = "SELECT id FROM users WHERE phonenumber = @phonenumber;";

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
            }
            catch (Exception v)
            {
                // yeah, gl
                return 0;
            }
            return 0;
        }

        public async Task<string> GetEmail(int id)
        {
            var result = "";
            string[] variables =
            {
                "id",
            };

            string[] values =
            {
                id.ToString(),
            };

            string command = "SELECT email FROM users WHERE id = CAST(@id AS INTEGER);";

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
                return result;
            }
            catch (Exception v)
            {
                // yeah, gl
                return "User Does not Exist";
            }
            return "User Does not Exist";
        }

        public async Task<bool> CheckUserPass(string Pass, int ID)
        {
            var result = "";
            string[] variables =
            {
                "password",
                "id"
            };

            string[] values =
            {
                Pass,
                ID.ToString()
            };

            string command = "SELECT password FROM users WHERE id = @id;";

            try
            {
                result = await DB.ExecuteCommandWithReturn(
                command,
                new[] { "fieldValue" },
                new[] { Pass, ID.ToString() });
                if (H.ValidatePass(Pass, result))
                {
                    return true;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return false;
        }

        /*public async Task<string> LogUserIn(string Username, string Password)
        {
            int id = await GetUserID(Username);
            if (await CheckUserPass(Password, id))
            {
                await A.LogMeIn(HttpContext, id);
                return "exists";
            }
            return "Wrong Credentials or Account does not exist";
        }*/

        public async Task<string> ConfirmUser(string Password, string Username = null, string Email = null, string pnumber = null)
        {
            // add checks
            Validator V = new Validator();

            if (!String.IsNullOrEmpty(Username))
            {
                if (!V.ValidateString(Username))
                {
                    return "Invalid Username.";
                }
            }

            int ID = 0; ;
            if (!String.IsNullOrEmpty(Email))
            {
                if (!V.IsValidEmail(Email))
                {
                    return "Email Not Valid.";
                }
            }

            if (String.IsNullOrEmpty(Password))
            {
                return "Password is Missing.";
            }
            else if (!V.ValidateString(Password))
            {
                return "Invalid Password.";
            }

            if (!String.IsNullOrEmpty(Email))
            {
                var temp = await GetUserID("email", Email);
                if (temp < 1)
                {
                    return "User With Email " + Email + " Doesnt exist.";
                }
                else
                {
                    ID = temp;
                }
            }

            if (!String.IsNullOrEmpty(Username))
            {
                Console.WriteLine("did it");
                var temp = await GetUserID("username", Username);
                if (temp < 1)
                {
                    return "User With Username" + Username + "Doesnt exist.";
                }
                else
                {
                    ID = temp;
                }
            }

            bool result = false;
            try
            {
                try
                {
                    if (ID != 0)
                    {
                        result = await CheckUserPass(Password, ID);
                    }

                    if (result)
                    {
                        return "success";
                    }
                    else
                    {
                        return "Credentials Invalid or User Not Found.";
                    }
                    return "An Unknown Error Occurred.";
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return "An Unknown Error Occurred.";
        }

        public async Task SetupTheUser(int d)
        {
            ID = d;
            Username = await GetUsername(d);


        }

        public async Task<bool> CheckUserPrivacyField(int userID, string field)
        {
            var result = "";
            string[] allowedFields =
            {
                "showphonenumber",
                "showemail",
                "showpfp"
            };

            if (!allowedFields.Contains(field))
            {
                return false;
            }

            string command = "SELECT "+field+" FROM users WHERE id = @id;";

            try
            {
                result = await DB.ExecuteCommandWithReturn(
                command,
                new[] { "field", "id" },
                new[] { field, userID.ToString() });
                if (result == "true")
                {
                    return true;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return false;
        }

        public async Task<string> GenerateUserPrivacyXML(int ID, string entry)
        {
            var validuser = await GetUsername(ID);
            if (!String.IsNullOrEmpty(validuser))
            {
                string xml = "";
                bool trueorfalse = await CheckUserPrivacyField(ID, entry);
                if (entry == "showphonenumber")
                {
                     xml =
                        $"<value>" +
                            $"{trueorfalse.ToString()}" +
                        $"</value>";
                    return xml;
                }

                    xml =
                    $"<entry " +
                        $"name=\"{entry}\" " +
                        $"value=\"{trueorfalse.ToString()}\" " +
                    $"/>";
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
