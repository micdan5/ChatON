using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Webserver.Backend
{
    public class Validator
    {

        public string StripCDATA(string xmlentry)
        {
            if (!String.IsNullOrEmpty(xmlentry))
            {
                if (xmlentry.Contains("<![CDATA[") && xmlentry.EndsWith(']'))
                {
                    // i hope nobody tries trolling
                    xmlentry = xmlentry.Replace("<![CDATA[", "");
                    xmlentry.Remove(xmlentry.Length - 1, 1);
                    return xmlentry;
                }
                return xmlentry;
            }
            return xmlentry;
        }
        public bool IsValidEmail(string email)
        {
            var trimmedEmail = email.Trim();

            if (trimmedEmail.EndsWith("."))
            {
                return false;
            }
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == trimmedEmail;
            }
            catch
            {
                return false;
            }
        }

        public bool ValidateString(string Atring)
        {
            Regex r = new Regex("[^A-Z0-9.$ ]$");
            if (!r.IsMatch(Atring))
            {
                    return false;
            }
            return true;
        }

    }
}
