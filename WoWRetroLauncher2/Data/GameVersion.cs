using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WoWRetroLauncher2
{
    public struct GameVersion
    {
        public string id;
        public string displayName;
        public int version = 0;
        public string versionName = "";
        public int liveVersion = 0;
        public string liveVersionName = "";

        public string executableName;

        public string versionApiId;

        public bool found = false;

        public GameVersion(string id, string displayName, string executableName, string versionApiId)
        {
            this.id = id;
            this.displayName = displayName;
            this.executableName = executableName;
            this.versionApiId = versionApiId;
        }
    }
}
