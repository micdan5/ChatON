using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Webserver.Services;

namespace Webserver.Backend
{
    public class Versions
    {
        Configuration C = new Configuration();
        public string GetLatestVersion()
        {
            return C.ReadConfigValue("Versions:LatestWinRTVersion");
        }

        public bool NeedToUpdate(string Version)
        {
            int clientversion = 0;
            int latestversion = 0;
            var formattedversion = Version.Where(c => char.IsDigit(c)).ToArray();
            clientversion = int.Parse(formattedversion);
            var currentversion = C.ReadConfigValue("Versions:LatestWinRTVersion");
            var formattedversion2 = currentversion.Where(c => char.IsDigit(c)).ToArray();
            latestversion = int.Parse(formattedversion2);
            if (clientversion == latestversion)
            {
                return true;
            }
            return false;

        }
    }
}
