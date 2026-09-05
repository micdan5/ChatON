using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Webserver.Backend
{
    public class ErrorCodes
    {
        // Alternatively - CCS-00012
        private static string _AlreadyAccInUse = "CCS-00011";
        // Alternatively - 13003
        private static string _InvalidPhoneNumber = "CSS-11002";
        public static string AlreadyAccInUse
        {
            get
            {
                return _AlreadyAccInUse;
            }
            set
            {
                _AlreadyAccInUse = "CCS-00011";
            }
        }

        public static string InvalidPhoneNumber
        {
            get
            {
                return _InvalidPhoneNumber;
            }
            set
            {
                _InvalidPhoneNumber = "CCS-00011";
            }
        }

        public static string GenErrorXML(string errormessage, int status)
        {
            string xml =
                    $"<result>" +
                        $"<status>{status}</status>" +
                        $"<errormessage>{errormessage}</errormessage>" +
                    $"</result>";
            return xml;
        }
    }
}
