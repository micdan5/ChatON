using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Webserver.Services;

namespace Webserver.Backend
{
    public class DeviceRegister
    {
        Database DB = new Database();
        Hasher H = new Hasher();
        Users U = new Users();
        Authentication A = new Authentication();
        public async Task<string> RegisterDevice(int userID, string IMEI, string MODEL, string IMSI, string OSVERSION, string PLATFORM)
        {
            var confirm = await U.GetUsername(userID);
            if (String.IsNullOrEmpty(confirm))
            {
                return "User Doesnt Exist.";
            }
            Validator V = new Validator();
            if (V.ValidateString(IMEI) && V.ValidateString(MODEL) && V.ValidateString(IMSI) && V.ValidateString(OSVERSION) && V.ValidateString(PLATFORM))
            {
                return "Provided Values Were Not Valid. Ensure All Fields Are Valid.";
            }

            if (await IsIMEIValid(IMEI))
            {
                return "IMEI Already Exists.";
            }

            if (String.IsNullOrEmpty(IMEI))
            {
                return "Empty IMEI value.";
            }

            if (String.IsNullOrEmpty(MODEL))
            {
                return "Empty Model value.";
            }

            if (String.IsNullOrEmpty(IMSI))
            {
                return "Empty IMSI value.";
            }

            if (String.IsNullOrEmpty(OSVERSION))
            {
                return "Empty OSVERSION value.";
            }

            if (String.IsNullOrEmpty(PLATFORM))
            {
                return "Empty PLATFORM value.";
            }

            IMEI = H.HashPass(IMEI);
            IMSI = H.HashPass(IMSI);

            string command = "INSERT INTO imeimap (imei, registered_to, osversion, model, platform, imsi) VALUES (@imei, @registered_to, @osversion, @model, @platform, @imsi)";

            try
            {
                await DB.ExecuteCommand(
                command,
                new[] { "imei", "registered_to", "osversion", "model", "platform", "imsi" },
                new[] { IMEI, userID.ToString(), OSVERSION, MODEL, PLATFORM, IMSI });
                try
                {
                    command = "UPDATE users SET owned_imeis = array_append(owned_imeis, @imei) WHERE id = CAST(@id AS INTEGER);";
                    await DB.ExecuteCommand(
                    command,
                    new[] { "imei", "id" },
                    new[] { IMEI, userID.ToString() });
                    return "success";

                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return "An Unknown Error Occurred.";
        }

        public async Task<int> WhoThisIMEIBelongsTo(string IMEI)
        {
            IMEI = H.HashPass(IMEI);
            string command = "SELECT registered_to FROM imeimap WHERE imei = @imei";

            try
            {
                var result = await DB.ExecuteCommandWithReturn(
                command,
                new[] { "imei" },
                new[] { IMEI });
                return int.Parse(result);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return 0;
            }
        }

        public async Task<string> GetAValueFromIMEI(string IMEI, string value)
        {
            IMEI = H.HashPass(IMEI);
            string command = "SELECT @value FROM imeimap WHERE imei = @imei";
            string result = "";
            try
            {
                result = await DB.ExecuteCommandWithReturn(
                command,
                new[] { "imei", "value" },
                new[] { IMEI, value });
                return result;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return result;
            }
        }

        public async Task<string[]> GetAllUserIMEIs(int userID)
        {
            var validuser = await U.GetUsername(userID);
            if (String.IsNullOrEmpty(validuser))
            {
                return new string[] { };
            }
            string command = "SELECT owned_imeis FROM users WHERE id = @id";
            string result = "";
            try
            {
                result = await DB.ExecuteCommandWithReturn(
                command,
                new[] { "id" },
                new[] { userID.ToString() });
                string[] splitresult = result.Trim('{', '}').Split(',');

                return splitresult;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return new string[] { };
            }
        }

        public async Task<int> HowManyDevicesDoesUserOwn(string userID)
        {
            string command = "SELECT COUNT(*) FROM imeimap WHERE registered_to = @id";

            try
            {
                var result = await DB.ExecuteCommandWithReturn(
                command,
                new[] { "id" },
                new[] { userID.ToString() });
                return int.Parse(result);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return 0;
            }
        }

        public async Task<bool> IsIMEIValid(string IMEI)
        {
            IMEI = H.HashPass(IMEI);
            string command = "SELECT * FROM imeimap WHERE IMEI = @imei";

            try
            {
                var result = await DB.ExecuteCommandWithReturn(
                command,
                new[] { "imei" },
                new[] { IMEI });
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
        }


        public async Task<string> GenerateDeviceMapXML(int userID, string IMEI, string originalImei = "")
        {
            IMEI = H.HashPass(IMEI);
            var validuser = await U.GetUsername(userID);
            bool validimei = await IsIMEIValid(IMEI);
            if (!String.IsNullOrEmpty(validuser))
            {
                if (validimei)
                {
                    var model = await GetAValueFromIMEI(IMEI, "model");
                    if (String.IsNullOrEmpty(model))
                    {
                        model = "";
                    }
                    var os = await GetAValueFromIMEI(IMEI, "osversion");
                    if (String.IsNullOrEmpty(os))
                    {
                        os = "";
                    }
                    var phoneNumber = await U.GetNeededFieldOfUser(userID, "phonenumber");
                    if (String.IsNullOrEmpty(phoneNumber))
                    {
                        phoneNumber = "";
                    }
                    var chatonid = userID;
                    if (userID < 1)
                    {
                        return "User Doesnt Exist.";
                    }
                    bool asked = false;
                    if (IMEI == originalImei)
                    {
                        // im pretty sure i couldve do it better
                        asked = true;
                    }


                    string xml =
                    $"<MappingInfo model=\"{model}\" " +
                        $"os=\"{os}\" " +
                        $"phoneNumber=\"{phoneNumber}\" " +
                        $"chatonid=\"{chatonid}\" " +
                        $"isAsker=\"{asked}\"/>";
                    // insert members info later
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
    }
}
