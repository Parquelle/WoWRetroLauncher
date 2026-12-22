using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Text.Json;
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
        private bool hasOpened;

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

        private CheckBox interfaceSoundsToggle;
        private CheckBox playSoundToggle;

        private CheckBox checkSoftwareUpdatesOnStartupToggle;
        private CheckBox warnOnOutdatedGameToggle;
        private CheckBox warnOnNoConnection;

        private Dictionary<string, string> screenshotsSettings;

        public LauncherSettingsWindow()
        {
            InitializeComponent();


            ((System.Windows.Controls.Image)FindName("Header")).MouseDown += OnMouseDownHeader;
            if (Settings.Default.interfaceSounds) new SoundPlayer(Properties.Resources.SettingsOpen).Play();

            InitDataPage();
            InitAppearancePage();
            InitInfoPage();
            InitAudioPage();
            InitMiscPage();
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
        }

        private void InitAudioPage()
        {
            interfaceSoundsToggle = InitCheckBox("InterfaceSounds", Settings.Default.interfaceSounds, ToggleInterfaceSounds);
            playSoundToggle = InitCheckBox("PlaySound", Settings.Default.playSound, TogglePlaySound);
        }

        private void InitMiscPage()
        {

            checkSoftwareUpdatesOnStartupToggle = InitCheckBox("CheckUpdatesOnStartup", Settings.Default.checkUpdatesOnStartup, ToggleCheckUpdatesOnStartup);
            warnOnOutdatedGameToggle = InitCheckBox("WarnOnOutdatedGame", Settings.Default.warnOnOutdatedGame, ToggleWarnOnOutdatedGame);
            warnOnNoConnection = InitCheckBox("WarnOnNoConnection", Settings.Default.warnOnNoConnection, ToggleWarnOnNoConnection);
        }

        private TextBox InitTextBox(string name, string setting)
        {
            TextBox _textBox = (TextBox)FindName(name);
            _textBox.Text = setting;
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

            Debug.Print("Selected " + _selectedStyle);

            Settings.Default.newsIconStyle = _selectedStyle;
            Settings.Default.Save();
        }

        private void ToggleWarnOnOutdatedGame(object sender, RoutedEventArgs e)
        {
            Settings.Default.warnOnOutdatedGame = warnOnOutdatedGameToggle.IsChecked.Value;
            Settings.Default.Save();
        }

        private void ToggleWarnOnNoConnection(object sender, RoutedEventArgs e)
        {
            bool _warnOnNoConnection = ((CheckBox)FindName("WarnOnNoConnection")).IsChecked.Value;
            Properties.Settings.Default.warnOnNoConnection = _warnOnNoConnection;
            Properties.Settings.Default.Save();
        }

        private void ToggleCheckUpdatesOnStartup(object sender, RoutedEventArgs e)
        {
            bool _enableCheckUpdatesOnStartup = ((CheckBox)FindName("CheckUpdatesOnStartup")).IsChecked.Value;
            Properties.Settings.Default.checkUpdatesOnStartup = _enableCheckUpdatesOnStartup;
            Properties.Settings.Default.Save();
        }

        private void ToggleInterfaceSounds(object sender, RoutedEventArgs e)
        {
            bool _enableInterfaceSounds = ((CheckBox)FindName("InterfaceSounds")).IsChecked.Value;
            Properties.Settings.Default.interfaceSounds = _enableInterfaceSounds;
            Properties.Settings.Default.Save();
        }

        private void TogglePlaySound(object sender, RoutedEventArgs e)
        {
            bool _enablePlaySound = ((CheckBox)FindName("PlaySound")).IsChecked.Value;
            Properties.Settings.Default.playSound = _enablePlaySound;
            Properties.Settings.Default.Save();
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
            if (Settings.Default.interfaceSounds) new SoundPlayer(Properties.Resources.ButtonClickLight).Play();
        }

        private void OnTabSwitch(object sender, SelectionChangedEventArgs e)
        {
            if (!hasOpened)
            {
                hasOpened = true;
                return;
            }
            if (Settings.Default.interfaceSounds) new SoundPlayer(Properties.Resources.ButtonClick).Play();
        }

        private void OnCheck(object sender, RoutedEventArgs e)
        {
            if (Settings.Default.interfaceSounds) new SoundPlayer(Properties.Resources.ButtonClickLight).Play();
        }
    }
}
