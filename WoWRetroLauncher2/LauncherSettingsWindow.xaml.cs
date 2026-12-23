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

        private CheckBox checkSoftwareUpdatesOnStartupToggle;
        private CheckBox warnOnOutdatedGameToggle;
        private CheckBox warnOnNoConnection;

        private Dictionary<string, string> screenshotsSettings;

        public LauncherSettingsWindow()
        {
            InitializeComponent();

            ((System.Windows.Controls.Image)FindName("Header")).MouseDown += OnMouseDownHeader;

            InitDataPage();
            InitAppearancePage();
            InitInfoPage();
            InitAudioPage();
            InitMiscPage();
        }

        protected override void OnLoad(object sender, RoutedEventArgs e)
        {
            base.OnLoad(sender, e);

            if (Settings.Default.interfaceSounds) new SoundPlayer(Properties.Resources.SettingsOpen).Play();
        }


        private void InitDataPage()
        {
            datapathField = InitTextBox("DatapathField", Settings.Default.gamepath);
        }

        private void InitAppearancePage()
        {
            splashDropdown = InitComboBox("SplashDropdown", OnSplashSelect, !Settings.Default.randomSplashes);
            foreach (Splash loopSplash in LauncherUtils.GetInstance().GetLoadedSplashData().splashes)
            {
                splashDropdown.Items.Add(loopSplash.name);
            }
            splashDropdown.SelectedValue = LauncherUtils.GetInstance().GetLoadedSplashData().splashes.Find(x => x.id.Equals(Settings.Default.selectedSplash))?.name;

            randomSplashesToggle = InitCheckBox("RandomSplashes", Settings.Default.randomSplashes, ToggleRandomSplashes);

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

            allowDeveloperSplashImagesToggle = InitCheckBox("DeveloperSplashImages", Settings.Default.allowDeveloperSplashImages, ToggleDeveloperSplashImages, Settings.Default.allowDeveloperSplashImages);
            allowDeveloperSplashTextToggle = InitCheckBox("DeveloperSplashText", Settings.Default.allowDeveloperSplashText, ToggleDeveloperSplashText);


            logoDropdown = InitComboBox("LogosDropdown", OnLogoSelect);
            foreach (Logo loopLogo in LauncherUtils.GetInstance().GetLogoData().logos)
            {
                logoDropdown.Items.Add(loopLogo.Name);
            }
            logoDropdown.SelectedValue = LauncherUtils.GetInstance().GetLogoData().logos.Find(x => x.Path.Equals(Settings.Default.selectedLogo)).Name;

        }

        private void InitInfoPage()
        {
            ignoreBlizzTrackerHotfixesToggle = InitCheckBox("IgnoreBlizzTrackerHotfixes", Settings.Default.ignoreHotfixesInBlizzTracker, ToggleIgnoreBlizzTrackerHotfixes);


            newsIconsDropdown = InitComboBox("NewsIconsDropdown", OnNewsIconStyleSelect);
            newsIconSettings = new Dictionary<string, string>();
            newsIconSettings["square"] = "Historically accurate";
            newsIconSettings["forums"] = "Forums style";
            foreach(string loopSetting in newsIconSettings.Values)
            {
                newsIconsDropdown.Items.Add(loopSetting);
            }
            newsIconsDropdown.SelectedValue = newsIconSettings[Settings.Default.newsIconStyle];

            newsSection1Dropdown = InitComboBox("NewsSection1Dropdown", OnNewsSectionSelect);
            foreach(NewsDataCollection loopCollect in LauncherUtils.GetInstance().GetNewsData().Values)
            {
                newsSection1Dropdown.Items.Add(loopCollect.title);
            }
            newsSection1Dropdown.SelectedValue = LauncherUtils.GetInstance().GetNewsData()[Settings.Default.NewsSection1].title;

            newsSection2Dropdown = InitComboBox("NewsSection2Dropdown", OnNewsSectionSelect);
            newsSection2Dropdown.Items.Add("None");
            foreach (NewsDataCollection loopCollect in LauncherUtils.GetInstance().GetNewsData().Values)
            {
                newsSection2Dropdown.Items.Add(loopCollect.title);
            }
            if (Settings.Default.NewsSection2.Equals("none"))
                newsSection2Dropdown.SelectedValue = "None";
            else
                newsSection2Dropdown.SelectedValue = LauncherUtils.GetInstance().GetNewsData()[Settings.Default.NewsSection2].title;

            newsSection3Dropdown = InitComboBox("NewsSection3Dropdown", OnNewsSectionSelect);
            newsSection3Dropdown.Items.Add("None");
            foreach (NewsDataCollection loopCollect in LauncherUtils.GetInstance().GetNewsData().Values)
            {
                newsSection3Dropdown.Items.Add(loopCollect.title);
            }
            if (Settings.Default.NewsSection3.Equals("none"))
                newsSection3Dropdown.SelectedValue = "None";
            else
                newsSection3Dropdown.SelectedValue = LauncherUtils.GetInstance().GetNewsData()[Settings.Default.NewsSection3].title;

            newsSection1CountField = InitTextBox("NewsSection1Count", Settings.Default.NewsSection1Count.ToString(), OnNewsSectionCountInput);
            newsSection2CountField = InitTextBox("NewsSection2Count", Settings.Default.NewsSection2Count.ToString(), OnNewsSectionCountInput, !Settings.Default.NewsSection2.Equals("none"));
            newsSection3CountField = InitTextBox("NewsSection3Count", Settings.Default.NewsSection3Count.ToString(), OnNewsSectionCountInput, !Settings.Default.NewsSection3.Equals("none"));
        }

        private void InitAudioPage()
        {
            interfaceSoundsToggle = InitCheckBox("InterfaceSounds", Settings.Default.interfaceSounds, ToggleInterfaceSounds);
            playSoundToggle = InitCheckBox("PlaySound", Settings.Default.playSound, TogglePlaySound);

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
            playSoundDropdown.SelectedValue = playSoundSettings[Settings.Default.PlaySoundType];
        }

        private void InitMiscPage()
        {

            checkSoftwareUpdatesOnStartupToggle = InitCheckBox("CheckUpdatesOnStartup", Settings.Default.checkUpdatesOnStartup, ToggleCheckUpdatesOnStartup);
            warnOnOutdatedGameToggle = InitCheckBox("WarnOnOutdatedGame", Settings.Default.warnOnOutdatedGame, ToggleWarnOnOutdatedGame);
            warnOnNoConnection = InitCheckBox("WarnOnNoConnection", Settings.Default.warnOnNoConnection, ToggleWarnOnNoConnection);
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
            Settings.Default.randomSplashes = randomSplashesToggle.IsChecked.Value;
            Settings.Default.Save();

            splashDropdown.IsEnabled = !Settings.Default.randomSplashes;
        }

        private void ToggleScreenshots(object sender, RoutedEventArgs e)
        {
            Settings.Default.useScreenshots = useScreenshotsToggle.IsChecked.Value;
            Settings.Default.Save();

            screenshotsDropdown.IsEnabled = Settings.Default.useScreenshots;
        }

        private void OnSplashSelect(object sender, SelectionChangedEventArgs e)
        {
            string _splashNameFromDropdown = splashDropdown.SelectedValue.ToString();
            Splash _selectedSplash = LauncherUtils.GetInstance().GetLoadedSplashData().splashes.Find(x => x.name.Equals(_splashNameFromDropdown));

            if(!Settings.Default.randomSplashes)
                LauncherUtils.GetInstance().SetSplash(_selectedSplash);

            Settings.Default.selectedSplash = _selectedSplash.id;
            Settings.Default.Save();
        }

        private void OnScreenshotsSelect(object sender, SelectionChangedEventArgs e)
        {
            string _screenshotSettingFromDropdown = screenshotsDropdown.SelectedValue.ToString();
            string _selectedScreenshots = screenshotsSettings.FirstOrDefault(x => x.Value.Equals(_screenshotSettingFromDropdown)).Key;

            Settings.Default.selectedScreenshots = _selectedScreenshots;
            Settings.Default.Save();
        }

        private void OnLogoSelect(object sender, SelectionChangedEventArgs e)
        {
            string _logoNameFromDropdown = logoDropdown.SelectedValue.ToString();
            Logo _selectedLogo = LauncherUtils.GetInstance().GetLogoData().logos.Find(x => x.Name.Equals(_logoNameFromDropdown));

            LauncherUtils.GetInstance().SetLogo(_selectedLogo);

            Settings.Default.selectedLogo = _selectedLogo.Path;
            Settings.Default.Save();
        }

        private void ToggleDeveloperSplashImages(object sender, RoutedEventArgs e)
        {
            Settings.Default.allowDeveloperSplashImages = allowDeveloperSplashImagesToggle.IsChecked.Value;
            Settings.Default.Save();
        }

        private void ToggleDeveloperSplashText(object sender, RoutedEventArgs e)
        {
            Settings.Default.allowDeveloperSplashText = allowDeveloperSplashTextToggle.IsChecked.Value;
            Settings.Default.Save();

            allowDeveloperSplashImagesToggle.IsEnabled = Settings.Default.allowDeveloperSplashText;
        }

        private void ToggleIgnoreBlizzTrackerHotfixes(object sender, RoutedEventArgs e)
        {
            Settings.Default.ignoreHotfixesInBlizzTracker = ignoreBlizzTrackerHotfixesToggle.IsChecked.Value;
            Settings.Default.Save();
        }

        private void OnNewsIconStyleSelect(object sender, SelectionChangedEventArgs e)
        {
            string _styleFromDropdown = newsIconsDropdown.SelectedValue.ToString();
            string _selectedStyle = newsIconSettings.FirstOrDefault(x => x.Value.Equals(_styleFromDropdown)).Key;

            Settings.Default.newsIconStyle = _selectedStyle;
            Settings.Default.Save();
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
                Settings.Default.NewsSection2 = _selectedNews;
            }
            else if (e.OriginalSource == newsSection3Dropdown)
            {
                if(newsSection3CountField != null)
                    newsSection3CountField.IsEnabled = !_selectedNews.Equals("none");
                Settings.Default.NewsSection3 = _selectedNews;
            }
            else
                Settings.Default.NewsSection1 = _selectedNews;
            Settings.Default.Save();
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
                Settings.Default.NewsSection1Count = 1;
                Settings.Default.Save();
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
                    Settings.Default.NewsSection2Count = _count;
                else if (e.OriginalSource == newsSection3CountField)
                    Settings.Default.NewsSection3Count = _count;
                else
                    Settings.Default.NewsSection1Count = _count;
                Settings.Default.Save();
            } catch(Exception ex)
            {
                input.Text = Settings.Default.NewsSection1Count.ToString();
            }
        }

        private void ToggleWarnOnOutdatedGame(object sender, RoutedEventArgs e)
        {
            Settings.Default.warnOnOutdatedGame = warnOnOutdatedGameToggle.IsChecked.Value;
            Settings.Default.Save();
        }

        private void ToggleWarnOnNoConnection(object sender, RoutedEventArgs e)
        {
            bool _warnOnNoConnection = ((CheckBox)FindName("WarnOnNoConnection")).IsChecked.Value;
            Settings.Default.warnOnNoConnection = _warnOnNoConnection;
            Settings.Default.Save();
        }

        private void ToggleCheckUpdatesOnStartup(object sender, RoutedEventArgs e)
        {
            bool _enableCheckUpdatesOnStartup = ((CheckBox)FindName("CheckUpdatesOnStartup")).IsChecked.Value;
            Settings.Default.checkUpdatesOnStartup = _enableCheckUpdatesOnStartup;
            Settings.Default.Save();
        }

        private void ToggleInterfaceSounds(object sender, RoutedEventArgs e)
        {
            bool _enableInterfaceSounds = ((CheckBox)FindName("InterfaceSounds")).IsChecked.Value;
            Settings.Default.interfaceSounds = _enableInterfaceSounds;
            Settings.Default.Save();
        }

        private void TogglePlaySound(object sender, RoutedEventArgs e)
        {
            bool _enablePlaySound = ((CheckBox)FindName("PlaySound")).IsChecked.Value;
            Settings.Default.playSound = _enablePlaySound;
            Settings.Default.Save();
        }

        private void OnPlaySoundSelect(object sender, SelectionChangedEventArgs e)
        {
            string _soundFromDropdown = playSoundDropdown.SelectedValue.ToString();
            string _selectedSound = playSoundSettings.FirstOrDefault(x => x.Value.Equals(_soundFromDropdown)).Key;

            Settings.Default.PlaySoundType = _selectedSound;
            Settings.Default.Save();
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
            if (Settings.Default.interfaceSounds) new SoundPlayer(Properties.Resources.ButtonClickLight).Play();
        }

        private void OnTabSwitch(object sender, SelectionChangedEventArgs e)
        {
            if (!HasLoaded()) return;
            if (Settings.Default.interfaceSounds) new SoundPlayer(Properties.Resources.ButtonClick).Play();
        }

        private void OnCheck(object sender, RoutedEventArgs e)
        {
            if (!HasLoaded()) return;
            if (Settings.Default.interfaceSounds) new SoundPlayer(Properties.Resources.ButtonClickLight).Play();
        }
    }
}
