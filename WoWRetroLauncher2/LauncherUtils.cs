using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Media;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using WoWRetroLauncher2.Properties;

namespace WoWRetroLauncher2
{
    public class LauncherUtils
    {
        private static LauncherUtils instance;

        public int launcherVersionNumber = 10;
        public string launcherVersionName = "2.0.0";

        private Dictionary<string, GameVersion> gameVersions;
        private string selectedGameVersion;

        public Skin currentSkin;
        private Dictionary<string, Skin> skins;

        private Splash currentSplash;
        private SplashData splashData;
        private OnlineSplashData onlineSplashData;
        private BitmapImage splashScreenshot;

        private Dictionary<string, NewsDataCollection> newsData;
        private Dictionary<NewsDataType, string> newsSources;
        private Logo currentLogo;
        private LogoData logoData;

        private ProfileDataObject profileData;
        private Profile currentProfile;

        public event EventHandler<GamePathValidatedEventArgs> GamePathValidatedEvent;
        public event EventHandler<GameVersionSelectEventArgs> GameVersionSelectEvent;
        public event EventHandler SplashesLoadedEvent;
        public event EventHandler SplashUpdatedEvent;
        public event EventHandler OnlineSplashDownloadedEvent;
        public event EventHandler LogoUpdatedEvent;
        public event EventHandler NewsUpdateEvent;
        public event EventHandler<NewsDownloadedEventArgs> NewsDownloadedEvent;
        public event EventHandler SkinUpdatedEvent;


        public LauncherUtils()
        {
            if (instance == null)
                instance = this;
            else return;

            Init();
        }

        public static LauncherUtils GetInstance()
        {
            if (instance == null)
                instance = new LauncherUtils();

            return instance;
        }

        public void Init()
        {
            gameVersions = new Dictionary<string, GameVersion>
            {
                {"_retail_", new GameVersion("_retail_", "Retail", "Wow.exe", "wow") },
                {"_classic_era_", new GameVersion("_classic_era_", "Classic", "WowClassic.exe", "wow_classic_era") },
                {"_classic_", new GameVersion("_classic_", "MoP Classic", "WowClassic.exe", "wow_classic") },
                {"_anniversary_", new GameVersion("_anniversary_", "TBC Anniversary", "WowClassic.exe", "wow_anniversary") },
                {"_forever_", new GameVersion("_forever_", "Forever", "Wow.exe", "wowf") },
                {"_ptr_", new GameVersion("_ptr_", "PTR: Retail", "WowT.exe", "wowt") },
                {"_xptr_", new GameVersion("_xptr_", "PTR: Retail 2", "WowT.exe", "wowxptr") },
                {"_classic_era_ptr_", new GameVersion("_classic_era_ptr_", "PTR: Classic", "WowClassicT.exe", "wow_classic_era_ptr") },
                {"_classic_ptr_", new GameVersion("_classic_ptr_", "PTR: MoP Classic", "WowClassicT.exe", "wow_classic_ptr") },
                {"_classic_beta_", new GameVersion("_classic_beta_", "PTR: Forever", "WowT.exe", "wow_classic_beta") },
                //{"_beta_", new GameVersion("_beta_", "Beta: Retail", "WowB.exe", "wow_beta") },
            };

            skins = new Dictionary<string, Skin> {
                { "vanillainstaller", new Skin("vanillainstaller", "Vanilla Installer", "VanillaInstaller") },
                { "vanilla", new Skin("vanilla", "Vanilla", "") },
                { "wotlk", new Skin("wotlk", "Wrath of the Lich King", "Wotlk") }
             };

            splashData = JsonSerializer.Deserialize<SplashData>(Encoding.UTF8.GetString(Resources.Splashes));

            newsSources = new Dictionary<NewsDataType, string>
            {
                {NewsDataType.Official, "https://news.blizzard.com/en-gb/api/news/blizzard?feedCxpProductIds[]=blt2caca37e42f19839" },
                {NewsDataType.BlizzTracker, "https://eu.forums.blizzard.com/en/wow/groups/blizzard-tracker/posts.json" },
                {NewsDataType.Wowhead, "https://www.wowhead.com/news/rss/all-wow" },
            };

            newsData = new Dictionary<string, NewsDataCollection>
            {
                { "official", new NewsDataCollection(NewsDataType.Official, "News", "newsicon", "https://news.blizzard.com/en-gb/api/news/blizzard?feedCxpProductIds[]=blt2caca37e42f19839") },
                { "blizztracker", new NewsDataCollection(NewsDataType.BlizzTracker, "Blizzard Tracker", "blizzicon", "https://eu.forums.blizzard.com/en/wow/groups/blizzard-tracker/posts.json") },
                { "forums", new NewsDataCollection(NewsDataType.Forums, "Forums", "forumicon", "https://eu.forums.blizzard.com/en/wow/latest.json") },
                { "forums_community", new NewsDataCollection(NewsDataType.Forums, "Forums (Community)", "forumicon", "https://eu.forums.blizzard.com/en/wow/c/community/6/l/latest.json?filter=latest") },
                { "forums_gameplay", new NewsDataCollection(NewsDataType.Forums, "Forums (Gameplay)", "forumicon", "https://eu.forums.blizzard.com/en/wow/c/gameplay/47/l/latest.json?filter=latest") },
                { "forums_pvp", new NewsDataCollection(NewsDataType.Forums, "Forums (PvP)", "forumicon", "https://eu.forums.blizzard.com/en/wow/c/pvp/18/l/latest.json?filter=latest") },
                { "forums_classes", new NewsDataCollection(NewsDataType.Forums, "Forums (Classes)", "forumicon", "https://eu.forums.blizzard.com/en/wow/c/pvp/18/l/latest.json?filter=latest") },
                { "forums_classic", new NewsDataCollection(NewsDataType.Forums, "Forums (Classic)", "forumicon", "https://eu.forums.blizzard.com/en/wow/c/wow-classic/249/l/latest.json?filter=latest") },
                { "forums_forever", new NewsDataCollection(NewsDataType.Forums, "Forums (Forever)", "forumicon", "https://eu.forums.blizzard.com/en/wow/c/wow-forever/359/l/latest.json?filter=latest") },
                { "forums_dev", new NewsDataCollection(NewsDataType.Forums, "Forums (Development)", "forumicon", "https://eu.forums.blizzard.com/en/wow/c/in-development/21/l/latest.json?filter=latest") },
                { "wowhead", new NewsDataCollection(NewsDataType.Wowhead, "Wowhead", "wowheadicon", "https://www.wowhead.com/news/rss/all-wow") },
                { "wowhead_retail", new NewsDataCollection(NewsDataType.Wowhead, "Wowhead (Retail)", "wowheadicon", "https://www.wowhead.com/news/rss/retail") },
                { "wowhead_classic", new NewsDataCollection(NewsDataType.Wowhead, "Wowhead (Classic)", "wowheadicon", "https://www.wowhead.com/news/rss/classic") },
                { "wowhead_forever", new NewsDataCollection(NewsDataType.Wowhead, "Wowhead (Forever)", "wowheadicon", "https://www.wowhead.com/news/rss/forever") },
                { "wowhead_dev", new NewsDataCollection(NewsDataType.Wowhead, "Wowhead (Development)", "wowheadicon", "https://www.wowhead.com/news/rss/in-dev") },
            };

            logoData = JsonSerializer.Deserialize<LogoData>(Encoding.UTF8.GetString(Resources.Logos));

            profileData = JsonSerializer.Deserialize<ProfileDataObject>(Settings.Default.ProfileData);
        }

        public async Task<SoftwareUpdateResult> CheckForSoftwareUpdates()
        {
            HttpClient client = new HttpClient();
            try
            {
                HttpResponseMessage response = await client.GetAsync("https://raw.githubusercontent.com/Parquelle/WoWRetroLauncher/refs/heads/master/docs/version.html");
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();

                if (launcherVersionNumber < int.Parse(responseBody.Split("\n")[0]))
                {
                    return SoftwareUpdateResult.UpdateAvailable;
                }
                else
                {
                    return SoftwareUpdateResult.UpToDate;
                }
            }
            catch (HttpRequestException e)
            {
                return SoftwareUpdateResult.NoConnection;
            }
        }


        public SplashData GetLoadedSplashData()
        {
            return splashData;
        }

        public void SetRandomSplash()
        {
            SetSplash(splashData.splashes[new Random().Next(0, splashData.splashes.Count)]);
        }

        public void SetSplashFromId(string splashId)
        {
            Splash splash = splashData.splashes.Find(x => x.id.Equals(splashId));
            if(splash != null)
                SetSplash(splash);
        }

        public void SetSplash(Splash splash)
        {
            currentSplash = splash;

            SplashUpdatedEvent?.Invoke(this, new EventArgs());
        }

        public Splash GetCurrentSplash()
        {
            return currentSplash;
        }

        public OnlineSplashData GetOnlineSplashData()
        {
            return onlineSplashData;
        }

        public async void DownloadOnlineSplashInformation()
        {
            HttpClient client = new HttpClient();
            try
            {
                HttpResponseMessage response = await client.GetAsync("https://raw.githubusercontent.com/Parquelle/WoWRetroLauncher/refs/heads/2.0/docs/splash.json");
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();
                OnlineSplashData data = JsonSerializer.Deserialize<OnlineSplashData>(responseBody);

                onlineSplashData = data;

                // TODO: Subscribe in MainWindow and ApplySplash(currentSplash)
                OnlineSplashDownloadedEvent?.Invoke(this, new EventArgs());
            }
            catch
            { }
        }

        public void FindSplashScreenshot(string folder = "")
        {
            List<string> possibleScreenshots = new List<string>();
            foreach(GameVersion loopVersion in gameVersions.Values)
            {
                string _screenshotsPath = $"{Settings.Default.GamePath}/{loopVersion.id}/Screenshots";
                if (!Directory.Exists(_screenshotsPath))
                    continue;

                foreach(string loopFileName in Directory.GetFiles(_screenshotsPath))
                {
                    if (!loopFileName.EndsWith(".jpg"))
                        continue;

                    possibleScreenshots.Add(loopFileName);
                }
            }


            //string[] files = Directory.GetFiles($"{Settings.Default.gamepath}/{path}/screenshots");

            string path = possibleScreenshots[new Random().Next(0, possibleScreenshots.Count)];
            splashScreenshot = new BitmapImage(new Uri(path, UriKind.Absolute));
        }

        public BitmapImage GetSplashScreenshot()
        {
            return splashScreenshot;
        }

        public LogoData GetLogoData()
        {
            return logoData;
        }

        public void SetLogoFromId(string logoId)
        {
            Logo logo = logoData.logos.Find(x => x.Path.Equals(logoId));
            if(logo != null)
                SetLogo(logo);
        }

        public void SetLogo(Logo logo)
        {
            currentLogo = logo;

            LogoUpdatedEvent?.Invoke(this, new EventArgs());
        }

        public Logo GetCurrentLogo()
        {
            return currentLogo;
        }

        public void SetGameVersion(string version)
        {
            Debug.Print("SET GAME VERSION TO " + version);
            selectedGameVersion = version;

            ProfileMapping _mapping = profileData.ProfileMappings.FirstOrDefault(x => x.MappedVersion.Equals(version));
            if (_mapping == null)
                SetProfile(null);
            else
                SetProfileById(_mapping.MappedProfile);

            Settings.Default.SelectedVersion = selectedGameVersion;
            Settings.Default.Save();

            GameVersionSelectEvent?.Invoke(this, new GameVersionSelectEventArgs(gameVersions[selectedGameVersion]));
        }

        public void SetGameVersionFromName(string versionName)
        {
            Debug.Print("SET GAME VERSION FROM NAME TO " + versionName);
            selectedGameVersion = gameVersions.First(x => x.Value.displayName == versionName).Key;
            SetGameVersion(selectedGameVersion);
        }

        public GameVersion GetSelectedGameVersion()
        {
            return gameVersions[selectedGameVersion];
        }

        public bool ValidateGamePath(string _path)
        {
            bool _anyGameFound = false;
            foreach (string loopVersion in gameVersions.Keys)
            { 
                if (File.Exists($"{_path}/{loopVersion}/{gameVersions[loopVersion].executableName}"))
                {
                    if(!_anyGameFound)
                    {
                        Settings.Default.GamePath = _path;
                        Settings.Default.Save();
                        _anyGameFound = true;
                    }

                    GameVersion _version = gameVersions[loopVersion];
                    string _fileVersion = FileVersionInfo.GetVersionInfo($"{Settings.Default.GamePath}/{loopVersion}/{_version.executableName}").FileVersion;

                    _version.found = true;
                    _version.version = int.Parse(_fileVersion.Replace(".", ""));
                    _version.versionName = FormatGameVersionName(_fileVersion);

                    gameVersions[loopVersion] = _version;
                }
            }

            GamePathValidatedEvent?.Invoke(this, new GamePathValidatedEventArgs(_anyGameFound));
            return _anyGameFound;
        }

        private string FormatGameVersionName(string version)
        {
            string[] _splitVersionName = version.Split(".");
            string _versionName = _splitVersionName[0];
            for (int i = 1; i < _splitVersionName.Length; i++)
            {
                if (i == _splitVersionName.Length - 1)
                {
                    _versionName += $" ({_splitVersionName[i]})";
                    break;
                }
                _versionName += $".{_splitVersionName[i]}";
            }

            return _versionName;
        }

        public Dictionary<string, GameVersion> GetGameVersions()
        {
            return gameVersions;
        }


        public async Task<SoftwareUpdateResult> CheckForGameUpdates()
        {
            HttpClient client = new HttpClient();
            try
            {
                int availableUpdates = 0;
                foreach (string loopVersionId in gameVersions.Keys)
                {
                    GameVersion loopVersion = gameVersions[loopVersionId];
                    if (!loopVersion.found) continue;

                    HttpResponseMessage response = await client.GetAsync($"https://blizztrack.com/api/manifest/{loopVersion.versionApiId}/versions");
                    response.EnsureSuccessStatusCode();
                    string responseBody = await response.Content.ReadAsStringAsync();
                    GameVersionObject data = JsonSerializer.Deserialize<GameVersionObject>(responseBody);

                    loopVersion.liveVersion = int.Parse(data.result.data[1].version_name.Replace(".", ""));
                    loopVersion.liveVersionName = FormatGameVersionName(data.result.data[1].version_name);
                    gameVersions[loopVersionId] = loopVersion;

                    if (gameVersions[loopVersionId].liveVersion > gameVersions[loopVersionId].version)
                    {
                        availableUpdates++;
                    }
                }

                return availableUpdates > 0 ? SoftwareUpdateResult.UpdateAvailable : SoftwareUpdateResult.UpToDate;
            }
            catch (Exception e)
            {
                foreach (string loopVersionId in gameVersions.Keys)
                {
                    GameVersion loopVersion = gameVersions[loopVersionId];
                    loopVersion.liveVersion = -1;
                    gameVersions[loopVersionId] = loopVersion;
                }
                return SoftwareUpdateResult.NoConnection;
            }
        }

        public Dictionary<string, NewsDataCollection> GetNewsData()
        {
            return newsData;
        }

        public async Task<bool> DownloadNewsData()
        {
            bool downloadComplete = false;
            foreach(string loopCollectionId in newsData.Keys)
            {
                if (!loopCollectionId.Equals((string) GetSetting("NewsSection1")) && !loopCollectionId.Equals((string)GetSetting("NewsSection2")) && !loopCollectionId.Equals((string)GetSetting("NewsSection3")))
                    continue;
                if (newsData[loopCollectionId].downloaded)
                {
                    if (!downloadComplete)
                        downloadComplete = true;
                    continue;
                }

                bool result = await newsData[loopCollectionId].DownloadNewsData();
                if (!downloadComplete)
                    downloadComplete = result;
            }

            NewsDownloadedEvent?.Invoke(this, new NewsDownloadedEventArgs(downloadComplete));
            return downloadComplete;
        }

        public void SaveProfile(string id, string name)
        {
            Profile _profile = new Profile();

            _profile.ProfileId = id;
            _profile.ProfileName = name;
            _profile.AllowDeveloperSplashImages = (bool) GetSetting("AllowDeveloperSplashImages");
            _profile.AllowDeveloperSplashText = (bool)GetSetting("AllowDeveloperSplashText");
            _profile.AllowSeasonalSplashText = (bool)GetSetting("AllowSeasonalSplashText");
            _profile.AllowSeasonalSplashImages = (bool)GetSetting("AllowSeasonalSplashImages");
            _profile.EnableInterfaceSounds = (bool)GetSetting("EnableInterfaceSounds");
            _profile.EnablePlaySound = (bool)GetSetting("EnablePlaySound");
            _profile.IgnoreHotfixesInBlizzardTracker = (bool)GetSetting("IgnoreHotfixesInBlizzardTracker");
            _profile.NewsIconStyle = (string)GetSetting("NewsIconStyle");
            _profile.NewsSection1 = (string)GetSetting("NewsSection1");
            _profile.NewsSection2 = (string)GetSetting("NewsSection2");
            _profile.NewsSection3 = (string)GetSetting("NewsSection3");
            _profile.NewsSection1Count = (int) GetSetting("NewsSection1Count");
            _profile.NewsSection2Count = (int)GetSetting("NewsSection2Count");
            _profile.NewsSection3Count = (int)GetSetting("NewsSection3Count");
            _profile.UseRandomSplashes = (bool)GetSetting("UseRandomSplashes");
            _profile.SelectedLogo = (string)GetSetting("SelectedLogo");
            _profile.SelectedPlaySound = (string)GetSetting("SelectedPlaySound"); 
            _profile.SelectedSplash = (string)GetSetting("SelectedSplash");
            _profile.AllowCustomTitleBars = (bool)GetSetting("AllowCustomTitleBars");
            _profile.IncludeTagsInRandomSplash = (string)GetSetting("IncludeTagsInRandomSplash");
            _profile.ExcludeTagsFromRandomSplash = (string)GetSetting("ExcludeTagsFromRandomSplash");
            _profile.SelectedSkin = (string)GetSetting("SelectedSkin");

            profileData.Profiles.Add(_profile);

            Settings.Default.ProfileData = JsonSerializer.Serialize(profileData);
        }

        public void SetSetting(string setting, object value)
        {
            if (currentProfile == null)
                if (Settings.Default.SelectedProfile.Length > 0 && profileData.Profiles.Find(x => x.ProfileId.Equals(Settings.Default.SelectedProfile)) != null)
                    currentProfile.GetType().GetProperty(setting).SetValue(profileData.Profiles.Find(x => x.ProfileId.Equals(Settings.Default.SelectedProfile)), value);
                else
                    Settings.Default[setting] = value;
            else
            {
                currentProfile.GetType().GetProperty(setting).SetValue(currentProfile, value);

            }

            Settings.Default.ProfileData = JsonSerializer.Serialize(profileData);
            Settings.Default.Save();
        }

        public object GetSetting(string setting)
        {
            if (currentProfile == null)
                if (Settings.Default.SelectedProfile.Length > 0 && profileData.Profiles.Find(x => x.ProfileId.Equals(Settings.Default.SelectedProfile)) != null)
                    return currentProfile.GetType().GetProperty(setting).GetValue(profileData.Profiles.Find(x => x.ProfileId.Equals(Settings.Default.SelectedProfile)));
                else
                    return Settings.Default[setting];
            return currentProfile.GetType().GetProperty(setting).GetValue(currentProfile);
        }

        public void SetProfileById(string id, bool saveToSettings = false)
        {
            SetProfile(profileData.Profiles.Find(x => x.ProfileId.Equals(id)), saveToSettings);
        }

        public void SetProfile(Profile profile, bool saveToSettings = false)
        {
            currentProfile = profile;

            if ((bool) GetSetting("UseRandomSplashes"))
                SetRandomSplash();
            else
                SetSplashFromId((string) GetSetting("SelectedSplash"));
            SetLogoFromId((string) GetSetting("SelectedLogo"));
            SetSkinById((string)GetSetting("SelectedSkin"));
            DownloadNewsData();

            if (saveToSettings)
                Settings.Default.SelectedProfile = profile != null ? profile.ProfileId : "";
        }

        public ProfileDataObject GetProfileData()
        {
            return profileData;
        }

        public Profile GetCurrentProfile()
        {
            return currentProfile;
        }

        public void MapVersionToProfile(string versionId, string profileId)
        {
            ProfileMapping _mapping = profileData.ProfileMappings.FirstOrDefault(x => x.MappedVersion.Equals(versionId));
            if (_mapping != null)
                profileData.ProfileMappings.Remove(profileData.ProfileMappings.FirstOrDefault(x => x.MappedVersion.Equals(versionId)));
            _mapping = new ProfileMapping();

            _mapping.MappedVersion = versionId;
            _mapping.MappedProfile = profileId;

            profileData.ProfileMappings.Add(_mapping);

            if (selectedGameVersion.Equals(versionId))
                SetProfileById(profileId);

            Settings.Default.ProfileData = JsonSerializer.Serialize(profileData);
            Settings.Default.Save();
        }

        public Dictionary<string, Skin> GetSkins()
        {
            return skins;
        }

        public void SetSkinById(string skinId)
        {
            SetSkin(skins[skinId]);
        }
        public void SetSkin(Skin skin)
        {
            currentSkin = skin;

            SkinUpdatedEvent?.Invoke(this, new EventArgs());
        }

        public Skin GetCurrentSkin()
        {
            return currentSkin;
        }
    }

    public enum SoftwareUpdateResult
    {
        NoConnection,
        UpdateAvailable,
        UpToDate
    }

    public class GamePathValidatedEventArgs : EventArgs
    {
        public bool valid;

        public GamePathValidatedEventArgs(bool valid)
        {
            this.valid = valid;
        }
    }

    public class GameVersionSelectEventArgs : EventArgs
    {
        public GameVersion gameVersion;
        public bool updateCheckDone;
        public bool updateCheckFailed;
        public bool upToDate;

        public GameVersionSelectEventArgs(GameVersion gameVersion)
        {
            this.gameVersion = gameVersion;
            this.updateCheckDone = gameVersion.liveVersion != 0;
            this.updateCheckFailed = gameVersion.liveVersion == -1;
            this.upToDate = updateCheckDone && !updateCheckFailed && gameVersion.version >= gameVersion.liveVersion;
        }
    }

    public class NewsDownloadedEventArgs : EventArgs
    {
        public bool valid;

        public NewsDownloadedEventArgs(bool valid)
        {
            this.valid = valid;
        }
    }
}
