using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WoWRetroLauncher2
{
    public class ProfileDataObject {
        public List<Profile> Profiles {  get; set; }
        public List<ProfileMapping> ProfileMappings { get; set; }

        public ProfileDataObject()
        {
            Profiles = new List<Profile>();
            ProfileMappings = new List<ProfileMapping>();
        }
    }

    public class ProfileMapping
    {
        public string MappedVersion { get; set; }
        public string MappedProfile { get; set; }
    }


    public class Profile
    {
        public string ProfileId { get; set; }
        public string ProfileName { get; set; }
        public string ProfileVersion { get; set; }

        public bool AllowCustomTitleBars { get; set; }
        public string SelectedSkin { get; set; }
        public string SelectedSplash { get; set; }
        public bool UseRandomSplashes { get; set; }
        public string IncludeTagsInRandomSplash { get; set; }
        public string ExcludeTagsFromRandomSplash { get; set; }
        public bool UseScreenshots { get; set; }
        public string SelectedScreenshots { get; set; }
        public bool AllowDeveloperSplashText { get; set; }
        public bool AllowDeveloperSplashImages { get; set; }
        public bool AllowSeasonalSplashText { get; set; }
        public bool AllowSeasonalSplashImages { get; set; }
        public string SelectedLogo { get; set; }
        public string NewsSection1 { get; set; }
        public string NewsSection2 { get; set; }
        public string NewsSection3 { get; set; }
        public int NewsSection1Count { get; set; }
        public int NewsSection2Count { get; set; }
        public int NewsSection3Count { get; set; }
        public bool IgnoreHotfixesInBlizzardTracker { get; set; }
        public string NewsIconStyle { get; set; }
        public bool EnableInterfaceSounds { get; set; }
        public bool EnablePlaySound { get; set; }
        public string SelectedPlaySound { get; set; }
    }
}
