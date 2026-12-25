using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WoWRetroLauncher2.Properties;

namespace WoWRetroLauncher2
{
    /// <summary>
    /// Interaction logic for LauncherSettings.xaml
    /// </summary>

    public partial class LauncherSettingsWindow : LauncherWindow
    {
        private TextBox datapathField;

        private ComboBox skinsDropdown;
        private ComboBox splashDropdown;
        private CheckBox randomSplashesToggle;
        private CheckBox useScreenshotsToggle;
        private ComboBox screenshotsDropdown;
        private CheckBox allowDeveloperSplashTextToggle;
        private CheckBox allowDeveloperSplashImagesToggle;
        private ComboBox logoDropdown;

        private CheckBox ignoreBlizzTrackerHotfixesToggle;
        private Dictionary<string, string> newsIconSettings;
        private ComboBox newsIconsDropdown;
        private ComboBox newsSection1Dropdown;
        private ComboBox newsSection2Dropdown;
        private ComboBox newsSection3Dropdown;

        private TextBox newsSection1CountField;
        private TextBox newsSection2CountField;
        private TextBox newsSection3CountField;

        private CheckBox interfaceSoundsToggle;
        private CheckBox playSoundToggle;
        private ComboBox playSoundDropdown;
        private Dictionary<string, string> playSoundSettings;

        private ComboBox profilesDropdown;
        private ComboBox mappedVersionsDropdown;
        private ComboBox mappedProfilesDropdown;

        private CheckBox checkSoftwareUpdatesOnStartupToggle;
        private CheckBox warnOnOutdatedGameToggle;
        private CheckBox warnOnNoConnection;

        private Dictionary<string, string> screenshotsSettings;

        private LauncherUtils utils;

        public LauncherSettingsWindow()
        {
            InitializeComponent();

            ((System.Windows.Controls.Image)FindName("Header")).MouseDown += OnMouseDownHeader;

            utils = LauncherUtils.GetInstance();

            InitDataPage();
            InitAppearancePage();
            InitInfoPage();
            InitAudioPage();
            InitProfilesPage();
            InitMiscPage();
        }

        protected override void OnLoad(object sender, RoutedEventArgs e)
        {
            base.OnLoad(sender, e);

            if ((bool) utils.GetSetting("EnableInterfaceSounds")) new SoundPlayer(Properties.Resources.SettingsOpen).Play();
        }


        private void InitDataPage()
        {
            datapathField = InitTextBox("DatapathField", Settings.Default.GamePath);
        }

        private void InitAppearancePage()
        {
            skinsDropdown = InitComboBox("SkinsDropdown", OnSkinSelect);
            foreach(Skin loopSkin in utils.GetSkins().Values)
            {
                skinsDropdown.Items.Add(loopSkin.name);
            }
            skinsDropdown.SelectedValue = utils.GetSkins()[(string)utils.GetSetting("SelectedSkin")].name;

            splashDropdown = InitComboBox("SplashDropdown", OnSplashSelect, !(bool) utils.GetSetting("UseRandomSplashes"));
            foreach (Splash loopSplash in LauncherUtils.GetInstance().GetLoadedSplashData().splashes)
            {
                splashDropdown.Items.Add(loopSplash.name);
            }
            splashDropdown.SelectedValue = LauncherUtils.GetInstance().GetLoadedSplashData().splashes.Find(x => x.id.Equals((string)utils.GetSetting("SelectedSplash")))?.name;

            randomSplashesToggle = InitCheckBox("RandomSplashes", (bool)utils.GetSetting("UseRandomSplashes"), ToggleRandomSplashes);

            /*
            useScreenshotsToggle = InitCheckBox("UseScreenshots", Settings.Default.useScreenshots, ToggleScreenshots);

            screenshotsDropdown = InitComboBox("ScreenshotsDropdown", OnScreenshotsSelect, Settings.Default.useScreenshots);
            screenshotsSettings = new Dictionary<string, string>();
            screenshotsSettings["all"] = "From any version";
            screenshotsDropdown.Items.Add(screenshotsSettings["all"]);
            foreach (string loopVersionId in LauncherUtils.GetInstance().GetGameVersions().Keys)
            {
                screenshotsSettings[loopVersionId] = $"Only {LauncherUtils.GetInstance().GetGameVersions()[loopVersionId].displayName}";
                screenshotsDropdown.Items.Add(screenshotsSettings[loopVersionId]);
            }
            screenshotsDropdown.SelectedValue = screenshotsSettings[Settings.Default.selectedScreenshots];
            */

            allowDeveloperSplashImagesToggle = InitCheckBox("DeveloperSplashImages", (bool)utils.GetSetting("AllowDeveloperSplashImages"), ToggleDeveloperSplashImages, (bool)utils.GetSetting("AllowDeveloperSplashText"));
            allowDeveloperSplashTextToggle = InitCheckBox("DeveloperSplashText", (bool)utils.GetSetting("AllowDeveloperSplashText"), ToggleDeveloperSplashText);


            logoDropdown = InitComboBox("LogosDropdown", OnLogoSelect);
            foreach (Logo loopLogo in LauncherUtils.GetInstance().GetLogoData().logos)
            {
                logoDropdown.Items.Add(loopLogo.Name);
            }
            logoDropdown.SelectedValue = LauncherUtils.GetInstance().GetLogoData().logos.Find(x => x.Path.Equals((string) utils.GetSetting("SelectedLogo"))).Name;

        }

        private void InitInfoPage()
        {
            ignoreBlizzTrackerHotfixesToggle = InitCheckBox("IgnoreBlizzTrackerHotfixes", (bool) utils.GetSetting("IgnoreHotfixesInBlizzardTracker"), ToggleIgnoreBlizzTrackerHotfixes);


            newsIconsDropdown = InitComboBox("NewsIconsDropdown", OnNewsIconStyleSelect);
            newsIconSettings = new Dictionary<string, string>();
            newsIconSettings["square"] = "Historically accurate";
            newsIconSettings["forums"] = "Forums style";
            foreach(string loopSetting in newsIconSettings.Values)
            {
                newsIconsDropdown.Items.Add(loopSetting);
            }
            newsIconsDropdown.SelectedValue = newsIconSettings[(string)utils.GetSetting("NewsIconStyle")];

            newsSection1Dropdown = InitComboBox("NewsSection1Dropdown", OnNewsSectionSelect);
            foreach(NewsDataCollection loopCollect in LauncherUtils.GetInstance().GetNewsData().Values)
            {
                newsSection1Dropdown.Items.Add(loopCollect.title);
            }
            newsSection1Dropdown.SelectedValue = LauncherUtils.GetInstance().GetNewsData()[(string) utils.GetSetting("NewsSection1")].title;

            newsSection2Dropdown = InitComboBox("NewsSection2Dropdown", OnNewsSectionSelect);
            newsSection2Dropdown.Items.Add("None");
            foreach (NewsDataCollection loopCollect in LauncherUtils.GetInstance().GetNewsData().Values)
            {
                newsSection2Dropdown.Items.Add(loopCollect.title);
            }
            if (((string) utils.GetSetting("NewsSection2")).Equals("none"))
                newsSection2Dropdown.SelectedValue = "None";
            else
                newsSection2Dropdown.SelectedValue = LauncherUtils.GetInstance().GetNewsData()[(string)utils.GetSetting("NewsSection2")].title;

            newsSection3Dropdown = InitComboBox("NewsSection3Dropdown", OnNewsSectionSelect);
            newsSection3Dropdown.Items.Add("None");
            foreach (NewsDataCollection loopCollect in LauncherUtils.GetInstance().GetNewsData().Values)
            {
                newsSection3Dropdown.Items.Add(loopCollect.title);
            }
            if (((string)utils.GetSetting("NewsSection3")).Equals("none"))
                newsSection3Dropdown.SelectedValue = "None";
            else
                newsSection3Dropdown.SelectedValue = LauncherUtils.GetInstance().GetNewsData()[(string)utils.GetSetting("NewsSection3")].title;

            newsSection1CountField = InitTextBox("NewsSection1Count", ((int) utils.GetSetting("NewsSection1Count")).ToString(), OnNewsSectionCountInput);
            newsSection2CountField = InitTextBox("NewsSection2Count", ((int)utils.GetSetting("NewsSection2Count")).ToString(), OnNewsSectionCountInput, !((string)utils.GetSetting("NewsSection2")).Equals("none"));
            newsSection3CountField = InitTextBox("NewsSection3Count", ((int)utils.GetSetting("NewsSection3Count")).ToString(), OnNewsSectionCountInput, !((string)utils.GetSetting("NewsSection3")).Equals("none"));
        }

        private void InitAudioPage()
        {
            interfaceSoundsToggle = InitCheckBox("InterfaceSounds", (bool) utils.GetSetting("EnableInterfaceSounds"), ToggleInterfaceSounds);
            playSoundToggle = InitCheckBox("PlaySound", (bool)utils.GetSetting("EnablePlaySound"), TogglePlaySound);

            playSoundDropdown = InitComboBox("PlaySoundDropdown", OnPlaySoundSelect);
            playSoundSettings = new Dictionary<string, string>
            {
                { "vanillainstaller", "Vanilla installer" },
                { "wrathinstaller", "WOTLK installer" },
                { "classic", "Cataclysm" },
                { "enterworld", "Enter world" },
            };
            foreach(string loopSetting in playSoundSettings.Values)
            {
                playSoundDropdown.Items.Add(loopSetting);
            }
            playSoundDropdown.SelectedValue = playSoundSettings[(string)utils.GetSetting("SelectedPlaySound")];
        }

        private void InitProfilesPage()
        {
            profilesDropdown = InitComboBox("ProfilesDropdown", OnProfileSelect);
            profilesDropdown.Items.Add("+ New profile");
            profilesDropdown.Items.Add("Default");
            foreach (Profile loopProfile in utils.GetProfileData().Profiles)
            {
                profilesDropdown.Items.Add(loopProfile.ProfileName);
            }
            if (utils.GetCurrentProfile() == null)
            {
                if(Settings.Default.SelectedProfile.Length > 0 && utils.GetProfileData().Profiles.Find(x => x.ProfileId.Equals(Settings.Default.SelectedProfile)) != null)
                    profilesDropdown.SelectedValue = utils.GetProfileData().Profiles.Find(x => x.ProfileId.Equals(Settings.Default.SelectedProfile));
                else
                    profilesDropdown.SelectedIndex = 1;
            }
            else
                profilesDropdown.SelectedValue = utils.GetCurrentProfile().ProfileName;

            mappedVersionsDropdown = InitComboBox("MappedVersionsDropdown", OnMappedVersionSelect);
            foreach (GameVersion loopGameVersion in utils.GetGameVersions().Values)
            {
                if(loopGameVersion.found)
                    mappedVersionsDropdown.Items.Add(loopGameVersion.displayName);
            }

            mappedProfilesDropdown = InitComboBox("MappedProfilesDropdown", OnMappedProfileSelect);
            mappedProfilesDropdown.Items.Add("Default");
            foreach (Profile loopProfile in utils.GetProfileData().Profiles)
            {
                mappedProfilesDropdown.Items.Add(loopProfile.ProfileName);
            }
        }

        private void InitMiscPage()
        {

            checkSoftwareUpdatesOnStartupToggle = InitCheckBox("CheckUpdatesOnStartup", Settings.Default.CheckUpdatesOnStartup, ToggleCheckUpdatesOnStartup);
            warnOnOutdatedGameToggle = InitCheckBox("WarnOnOutdatedGame", Settings.Default.WarnOnOutdatedGame, ToggleWarnOnOutdatedGame);
            warnOnNoConnection = InitCheckBox("WarnOnNoConnection", Settings.Default.WarnOnNoConnection, ToggleWarnOnNoConnection);
        }

        private TextBox InitTextBox(string name, string setting, RoutedEventHandler function = null, bool enabled = true)
        {
            TextBox _textBox = (TextBox)FindName(name);
            _textBox.Text = setting;
            if (function != null)
                _textBox.LostFocus += function;
            return _textBox;
        }

        private CheckBox InitCheckBox(string name, bool setting, RoutedEventHandler function, bool enabled = true)
        {
            CheckBox _checkBox = (CheckBox)FindName(name);
            _checkBox.IsChecked = setting;
            _checkBox.Checked += function;
            _checkBox.Unchecked += function;
            _checkBox.IsEnabled = enabled;

            return _checkBox;
        }

        private ComboBox InitComboBox(string name, SelectionChangedEventHandler function, bool enabled = true)
        {
            ComboBox _comboBox = (ComboBox)FindName(name);
            _comboBox.SelectionChanged += function;
            _comboBox.IsEnabled = enabled;

            return _comboBox;
        }

        public void LoadDatapath(object sender, EventArgs e)
        {
            OpenFolderDialog dialog = new OpenFolderDialog();
            var result = dialog.ShowDialog();
            if (result.ToString().Equals("True"))
            {
                bool validatedPath = LauncherUtils.GetInstance().ValidateGamePath(dialog.FolderName);
                if (validatedPath)
                    ((TextBox)FindName("DatapathField")).Text = dialog.FolderName;
                else
                    ShowDialog(new InvalidGamePathDialog());
            }
        }


        private void ToggleRandomSplashes(object sender, RoutedEventArgs e)
        {
            utils.SetSetting("UseRandomSplashes", randomSplashesToggle.IsChecked.Value);

            splashDropdown.IsEnabled = !Settings.Default.UseRandomSplashes;
        }

        private void ToggleScreenshots(object sender, RoutedEventArgs e)
        {
            utils.SetSetting("UseScreenshots", useScreenshotsToggle.IsChecked.Value);
            Settings.Default.Save();

            screenshotsDropdown.IsEnabled = Settings.Default.UseScreenshots;
        }

        private void OnSkinSelect(object sender, SelectionChangedEventArgs e)
        {
            string _skinNameFromDropdown = skinsDropdown.SelectedValue.ToString();
            Skin _selectedSkin = utils.GetSkins().FirstOrDefault(x => x.Value.name == _skinNameFromDropdown).Value;

            utils.SetSkin(_selectedSkin);

            utils.SetSetting("SelectedSkin", _selectedSkin.id);
        }

        private void OnSplashSelect(object sender, SelectionChangedEventArgs e)
        {
            string _splashNameFromDropdown = splashDropdown.SelectedValue.ToString();
            Splash _selectedSplash = LauncherUtils.GetInstance().GetLoadedSplashData().splashes.Find(x => x.name.Equals(_splashNameFromDropdown));

            if(!Settings.Default.UseRandomSplashes)
                LauncherUtils.GetInstance().SetSplash(_selectedSplash);

            utils.SetSetting("SelectedSplash", _selectedSplash.id);
        }

        private void OnScreenshotsSelect(object sender, SelectionChangedEventArgs e)
        {
            string _screenshotSettingFromDropdown = screenshotsDropdown.SelectedValue.ToString();
            string _selectedScreenshots = screenshotsSettings.FirstOrDefault(x => x.Value.Equals(_screenshotSettingFromDropdown)).Key;

            utils.SetSetting("SelectedScreenshots", _selectedScreenshots);
        }

        private void OnLogoSelect(object sender, SelectionChangedEventArgs e)
        {
            string _logoNameFromDropdown = logoDropdown.SelectedValue.ToString();
            Logo _selectedLogo = LauncherUtils.GetInstance().GetLogoData().logos.Find(x => x.Name.Equals(_logoNameFromDropdown));

            LauncherUtils.GetInstance().SetLogo(_selectedLogo);

            utils.SetSetting("SelectedLogo", _selectedLogo.Path);
        }

        private void ToggleDeveloperSplashImages(object sender, RoutedEventArgs e)
        {
            utils.SetSetting("AllowDeveloperSplashImages", allowDeveloperSplashImagesToggle.IsChecked);
        }

        private void ToggleDeveloperSplashText(object sender, RoutedEventArgs e)
        {
            utils.SetSetting("AllowDeveloperSplashText", allowDeveloperSplashTextToggle.IsChecked);

            allowDeveloperSplashImagesToggle.IsEnabled = (bool) utils.GetSetting("AllowDeveloperSplashText");
        }

        private void ToggleIgnoreBlizzTrackerHotfixes(object sender, RoutedEventArgs e)
        {
            utils.GetNewsData()["blizztracker"].downloaded = false;
            utils.SetSetting("IgnoreHotfixesInBlizzardTracker", ignoreBlizzTrackerHotfixesToggle.IsChecked);

            utils.DownloadNewsData();
        }

        private void OnNewsIconStyleSelect(object sender, SelectionChangedEventArgs e)
        {
            string _styleFromDropdown = newsIconsDropdown.SelectedValue.ToString();
            string _selectedStyle = newsIconSettings.FirstOrDefault(x => x.Value.Equals(_styleFromDropdown)).Key;

            utils.SetSetting("NewsIconStyle", _selectedStyle);

            utils.DownloadNewsData();
        }

        private void OnNewsSectionSelect(object sender, SelectionChangedEventArgs e)
        {
            ComboBox dropdown = newsSection1Dropdown;
            if (e.OriginalSource == newsSection2Dropdown)
                dropdown = newsSection2Dropdown;
            else if (e.OriginalSource == newsSection3Dropdown)
                dropdown = newsSection3Dropdown;

            string _newsFromDropdown = dropdown.SelectedValue.ToString();
            string _selectedNews = "";
            switch(_newsFromDropdown) {
                case "None":
                    _selectedNews = "none";
                    break;
                default:
                    _selectedNews = LauncherUtils.GetInstance().GetNewsData().FirstOrDefault(x => x.Value.title.Equals(_newsFromDropdown)).Key;
                    break;
            }


            if (e.OriginalSource == newsSection2Dropdown)
            {
                if(newsSection2CountField != null)
                    newsSection2CountField.IsEnabled = !_selectedNews.Equals("none");
                utils.SetSetting("NewsSection2", _selectedNews);
            }
            else if (e.OriginalSource == newsSection3Dropdown)
            {
                if(newsSection3CountField != null)
                    newsSection3CountField.IsEnabled = !_selectedNews.Equals("none");
                utils.SetSetting("NewsSection3", _selectedNews);
            }
            else
                utils.SetSetting("NewsSection1", _selectedNews);

            utils.DownloadNewsData();
        }

        private void OnNewsSectionCountInput(object sender, RoutedEventArgs e)
        {
            TextBox input = newsSection1CountField;
            if (e.OriginalSource == newsSection2CountField)
                input = newsSection2CountField;
            else if (e.OriginalSource == newsSection3CountField)
                input = newsSection3CountField;


            if (input.Text.Length == 0)
            {
                if (e.OriginalSource == newsSection2CountField)
                    utils.SetSetting("NewsSection2Count", 1);
                else if (e.OriginalSource == newsSection3CountField)
                    utils.SetSetting("NewsSection3Count", 1);
                else
                    utils.SetSetting("NewsSection1Count", 1);
                return;
            }
            try
            {
                int _count = int.Parse(input.Text);
                if (_count < 1)
                    _count = 1;
                if (_count > 24)
                    _count = 24;

                input.Text = _count.ToString();
                if (e.OriginalSource == newsSection2CountField)
                    utils.SetSetting("NewsSection2Count", _count);
                else if (e.OriginalSource == newsSection3CountField)
                    utils.SetSetting("NewsSection3Count", _count);
                else
                    utils.SetSetting("NewsSection1Count", _count);
            } catch(Exception ex)
            {
                if (e.OriginalSource == newsSection2CountField)
                    input.Text = (string) utils.GetSetting("NewsSection2Count");
                else if (e.OriginalSource == newsSection3CountField)
                    input.Text = (string)utils.GetSetting("NewsSection3Count");
                else
                    input.Text = (string)utils.GetSetting("NewsSection1Count");
            }

            utils.DownloadNewsData();
        }

        private void ToggleWarnOnOutdatedGame(object sender, RoutedEventArgs e)
        {
            Settings.Default.WarnOnOutdatedGame = warnOnOutdatedGameToggle.IsChecked.Value;
            Settings.Default.Save();
        }

        private void ToggleWarnOnNoConnection(object sender, RoutedEventArgs e)
        {
            bool _warnOnNoConnection = ((CheckBox)FindName("WarnOnNoConnection")).IsChecked.Value;
            Settings.Default.WarnOnNoConnection = _warnOnNoConnection;
            Settings.Default.Save();
        }

        private void ToggleCheckUpdatesOnStartup(object sender, RoutedEventArgs e)
        {
            bool _enableCheckUpdatesOnStartup = ((CheckBox)FindName("CheckUpdatesOnStartup")).IsChecked.Value;
            Settings.Default.CheckUpdatesOnStartup = _enableCheckUpdatesOnStartup;
            Settings.Default.Save();
        }

        private void ToggleInterfaceSounds(object sender, RoutedEventArgs e)
        {
            bool _enableInterfaceSounds = ((CheckBox)FindName("InterfaceSounds")).IsChecked.Value;
            utils.SetSetting("EnableInterfaceSounds", _enableInterfaceSounds);
        }

        private void TogglePlaySound(object sender, RoutedEventArgs e)
        {
            bool _enablePlaySound = ((CheckBox)FindName("PlaySound")).IsChecked.Value;
            utils.SetSetting("EnablePlaySound", _enablePlaySound);
        }

        private void OnPlaySoundSelect(object sender, SelectionChangedEventArgs e)
        {
            string _soundFromDropdown = playSoundDropdown.SelectedValue.ToString();
            string _selectedSound = playSoundSettings.FirstOrDefault(x => x.Value.Equals(_soundFromDropdown)).Key;

            utils.SetSetting("SelectedPlaySound", _selectedSound);
        }

        private void OnProfileSelect(object sender, SelectionChangedEventArgs e)
        {
            if (profilesDropdown.SelectedIndex == 0)
            {
                int profilesCount = utils.GetProfileData().Profiles.Count;
                ShowDialog(new NewProfileDialog());
                if(utils.GetProfileData().Profiles.Count > profilesCount)
                {
                    profilesDropdown.Items.Add(utils.GetProfileData().Profiles[utils.GetProfileData().Profiles.Count - 1].ProfileName);
                    profilesDropdown.SelectedIndex = utils.GetProfileData().Profiles.Count + 1;
                } else
                {
                    if (utils.GetCurrentProfile() != null)
                        profilesDropdown.SelectedValue = utils.GetCurrentProfile().ProfileName;
                    else
                        profilesDropdown.SelectedIndex = 0;
                }
                return;
            }
            if (profilesDropdown.SelectedIndex == 1)
            {
                utils.SetProfile(null, true);
                return;
            }
            string _profileFromDropdown = profilesDropdown.SelectedValue.ToString();
            string _selectedProfile = utils.GetProfileData().Profiles.FirstOrDefault(x => x.ProfileName.Equals(_profileFromDropdown)).ProfileId;

            utils.SetProfileById(_selectedProfile, true);
        }

        private void OnMappedVersionSelect(object sender, SelectionChangedEventArgs e)
        {
            string _versionFromDropdown = mappedVersionsDropdown.SelectedValue.ToString();
            string _selectedVersion = utils.GetGameVersions().FirstOrDefault(x => x.Value.displayName.Equals(_versionFromDropdown)).Value.id;

            ProfileMapping _mapping = utils.GetProfileData().ProfileMappings.FirstOrDefault(x => x.MappedVersion.Equals(_selectedVersion));
            if (_mapping == null)
                mappedProfilesDropdown.SelectedIndex = 0;
            else
            {
                Profile _profile = utils.GetProfileData().Profiles.FirstOrDefault(x => x.ProfileId.Equals(_mapping.MappedVersion));
                if (_profile == null)
                    mappedProfilesDropdown.SelectedIndex = 0;
                else
                    mappedProfilesDropdown.SelectedValue = _profile.ProfileName;
            }

        }

        private void OnMappedProfileSelect(object sender, SelectionChangedEventArgs e)
        {
            Profile _profile = null;
            if (mappedProfilesDropdown.SelectedIndex == 0)
            {
                return;
            }
            string _versionFromDropdown = mappedVersionsDropdown.SelectedValue.ToString();
            string _selectedVersion = utils.GetGameVersions().FirstOrDefault(x => x.Value.displayName.Equals(_versionFromDropdown)).Value.id;

            string _profileFromDropdown = mappedProfilesDropdown.SelectedValue.ToString();
            string _selectedProfile = utils.GetProfileData().Profiles.FirstOrDefault(x => x.ProfileName.Equals(_profileFromDropdown)).ProfileId;

            utils.MapVersionToProfile(_selectedVersion, _selectedProfile);
        }

        private void OnMouseDownHeader(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }

        public void Close(object sender, EventArgs e)
        {
            Close();
        }

        public void PlayLightButtonSound(object sender, EventArgs e)
        {
            if (!HasLoaded()) return;
            if ((bool) utils.GetSetting("EnableInterfaceSounds")) new SoundPlayer(Properties.Resources.ButtonClickLight).Play();
        }

        private void OnTabSwitch(object sender, SelectionChangedEventArgs e)
        {
            if (!HasLoaded()) return;
            if ((bool)utils.GetSetting("EnableInterfaceSounds")) new SoundPlayer(Properties.Resources.ButtonClick).Play();
        }

        private void OnCheck(object sender, RoutedEventArgs e)
        {
            if (!HasLoaded()) return;
            if ((bool)utils.GetSetting("EnableInterfaceSounds")) new SoundPlayer(Properties.Resources.ButtonClickLight).Play();
        }
    }
}
