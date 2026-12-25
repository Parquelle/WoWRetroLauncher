using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Media;
using System.Net.Http;
using System.Reflection.PortableExecutable;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml;
using System.Xml.Serialization;
using WoWRetroLauncher2;
using WoWRetroLauncher2.Properties;
using static System.Collections.Specialized.BitVector32;
using static WoWRetroLauncher2.MainWindow;

namespace WoWRetroLauncher2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : LauncherWindow
    {
        private float lastPlay;

        private LauncherUtils util;

        public MainWindow()
        {
            InitializeComponent();

            this.Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            util = new LauncherUtils();


            AssignButton("LinkBnet", OpenBnet);
            AssignButton("LinkNews", OpenNews);
            AssignButton("LinkSupport", OpenSupport);
            AssignButton("LinkForums", OpenForums);
            AssignButton("LinkArmory", OpenArmory);
            AssignMenuButton("MenuOptions", OpenSettings);

            AssignButton("VanillaInstallerSettings", OpenSettings);
            AssignButton("VanillaInstallerInfo", OpenInfo);

            foreach(Skin loopSkin in util.GetSkins().Values)
            {
                if (loopSkin.id.Equals("vanilla"))
                    continue;
                AssignButton($"{loopSkin.prefix}Play", EnterGame);
                AssignDropdown($"{loopSkin.prefix}GameVersions", OnVersionSelectSkin);
            }
            AssignButton("Play", EnterGame);
            AssignDropdown("GameVersions", OnVersionSelect);

            ((Grid)FindName("Titlebar")).MouseDown += OnMouseDownHeader;


            ((Grid)FindName("vanillainstaller")).Visibility = Visibility.Collapsed;
            ((Grid)FindName("vanilla")).Visibility = Visibility.Visible;
            ((Grid)FindName("wotlk")).Visibility = Visibility.Collapsed;



            util.GamePathValidatedEvent += OnGamePathValidated;
            util.GameVersionSelectEvent += OnGameVersionSelected;
            util.SplashUpdatedEvent += OnSplashUpdated;
            util.OnlineSplashDownloadedEvent += OnSplashUpdated;
            util.LogoUpdatedEvent += OnLogoUpdated;
            util.NewsDownloadedEvent += OnNewsDownloaded;
            util.SkinUpdatedEvent += OnSkinUpdated;



            util.SetProfileById(Settings.Default.SelectedProfile);

            /*
            util.SetSkinById((string)util.GetSetting("SelectedSkin"));
            if ((bool)util.GetSetting("UseRandomSplashes"))
                util.SetRandomSplash();
            else
                util.SetSplashFromId((string) util.GetSetting("SelectedSplash"));
            util.SetLogoFromId((string)util.GetSetting("SelectedLogo"));
            util.DownloadNewsData();
            */

            if (!util.ValidateGamePath(Settings.Default.GamePath))
                ShowDialog(new MissingGamePathDialog());
            else if (Settings.Default.SelectedVersion.Length > 0 && util.GetGameVersions()[Settings.Default.SelectedVersion].found)
                util.SetGameVersion(Settings.Default.SelectedVersion);

            util.DownloadOnlineSplashInformation();
        }

        private void OnSkinUpdated(object? sender, EventArgs e)
        {
            foreach(string loopSkinId in util.GetSkins().Keys)
            {
                if(util.GetSkins()[loopSkinId] == util.GetCurrentSkin())
                    ((Grid)FindName(loopSkinId)).Visibility = Visibility.Visible;
                else
                    ((Grid)FindName(loopSkinId)).Visibility = Visibility.Collapsed;
            }

            if(util.GetCurrentSkin().id.Equals("wotlk")) {
                ((Grid)FindName("Titlebar")).Visibility = Visibility.Visible;
                WindowStyle = WindowStyle.None;
            }
            else
            {
                ((Grid)FindName("Titlebar")).Visibility = Visibility.Collapsed;
                WindowStyle = WindowStyle.SingleBorderWindow;
            }
        }

        private void OnNewsDownloaded(object? sender, NewsDownloadedEventArgs e)
        {
            bool result = e.valid;
            foreach (Skin loopSkin in util.GetSkins().Values)
            {
                if (FindName($"{loopSkin.prefix}NewsPanel") == null)
                    continue;

                ((StackPanel)FindName($"{loopSkin.prefix}NewsPanel")).Children.Clear();

                if (result)
                {
                    ((Label)FindName($"{loopSkin.prefix}NewsStatus")).Visibility = Visibility.Collapsed;


                    int _count = (int)util.GetSetting("NewsSection1Count");
                    NewsDataCollection _collection = util.GetNewsData()[(string)util.GetSetting("NewsSection1")];
                    RenderNewsLine(_collection, _count, $"{loopSkin.prefix}NewsPanel");

                    if (!((string)util.GetSetting("NewsSection2")).Equals("none"))
                    {
                        _count = (int)util.GetSetting("NewsSection2Count");
                        _collection = util.GetNewsData()[(string)util.GetSetting("NewsSection2")];
                        RenderNewsLine(_collection, _count, $"{loopSkin.prefix}NewsPanel");
                    }
                    if (!((string)util.GetSetting("NewsSection3")).Equals("none"))
                    {
                        _count = (int)util.GetSetting("NewsSection3Count");
                        _collection = util.GetNewsData()[(string)util.GetSetting("NewsSection3")];
                        RenderNewsLine(_collection, _count, $"{loopSkin.prefix}NewsPanel");
                    }

                }
                else
                {
                    ((Label)FindName($"{loopSkin.prefix}NewsStatus")).Content = "Could not load news";
                }
            }
        }

        public void RenderNewsLine(NewsDataCollection collection, int lines, string panelName)
        {
            if (collection == null)
                return;

            NewsTitle header = new NewsTitle();
            header.Title = collection.title;
            if((bool) util.GetSetting("NewsIconStyle").Equals("forums"))
                header.IconSource = collection.iconPath;
            else
                header.IconSource = collection.iconPathSquare;
            ((StackPanel)FindName(panelName)).Children.Add(header);
            for (int i = 0; i < lines; i++)
            {
                string title = "ERROR";
                string link = "https://www.worldofwarcraft.com";

                if (i < collection.newsElements.Length)
                {
                    title = collection.newsElements[i].title;
                    link = collection.newsElements[i].link;
                }
                NewsLine line = new NewsLine();
                if(collection.sourceType == NewsDataType.BlizzTracker)
                {
                    header.LinkStyle = LinkStyleType.Blizzard;
                    line.LinkStyle = LinkStyleType.Blizzard;
                }
                line.Text = title;
                line.Link = link;
                if (i > 0)
                    ((StackPanel)FindName(panelName)).Children.Add(new Separator());
                ((StackPanel)FindName(panelName)).Children.Add(line);
            }
        }

        private void OnHyperlinkClick(object sender, RequestNavigateEventArgs e)
        {
            Process process = new Process();
            process.StartInfo.UseShellExecute = true;
            process.StartInfo.FileName = e.Uri.ToString();
            process.Start();
        }

        private void AssignButton(string buttonName, RoutedEventHandler function)
        {
            ((Button)FindName(buttonName)).Click += function;
        }

        private void AssignMenuButton(string buttonName, RoutedEventHandler function)
        {
            ((MenuItem)FindName(buttonName)).Click += function;
        }

        private void AssignDropdown(string dropdownName, SelectionChangedEventHandler function)
        {
            ((ComboBox)FindName(dropdownName)).SelectionChanged += function;
        }

        private void OnVersionSelect(object sender, SelectionChangedEventArgs e)
        {
            util.SetGameVersionFromName(((ComboBox)FindName("GameVersions")).SelectedValue.ToString());
        }

        private void OnVersionSelectSkin(object sender, SelectionChangedEventArgs e)
        {
            ((ComboBox)FindName("GameVersions")).SelectedValue = ((ComboBox)e.Source).SelectedValue;
        }

        private void OpenSettings(object sender, RoutedEventArgs e)
        {
            LauncherSettingsWindow window = new LauncherSettingsWindow();
            window.Owner = this;
            window.ShowDialog();

            if ((bool) util.GetSetting("EnableInterfaceSounds")) new SoundPlayer(Properties.Resources.SettingsClose).Play();
        }

        private void EnterGame(object sender, RoutedEventArgs e)
        {
            if (Environment.TickCount - lastPlay < 5000)
                return;

            if ((bool)util.GetSetting("EnablePlaySound"))
                PlayEnterGameSound(sender, e);

            lastPlay = Environment.TickCount;

            Process game = new Process();
            game.StartInfo.FileName = $"{Settings.Default.GamePath}/{util.GetSelectedGameVersion().id}/{util.GetSelectedGameVersion().executableName}";
            game.Start();

            this.WindowState = WindowState.Minimized;
        }

        private void OpenBnet(object sender, RoutedEventArgs e)
        {
            Process bnet = new Process();
            bnet.StartInfo.FileName = $"{Settings.Default.GamePath}/World of Warcraft Launcher.exe";
            bnet.Start();
        }

        private void OnSplashUpdated(object sender, EventArgs e)
        {
            Splash splash = util.GetCurrentSplash();
            BitmapImage _text = new BitmapImage(new Uri($"Resources/Splashes/Texts/{splash.text}.png", UriKind.Relative));
            BitmapImage _background = new BitmapImage(new Uri($"Resources/Splashes/Backgrounds/{splash.background}.png", UriKind.Relative));
            BitmapImage _foreground = new BitmapImage(new Uri($"Resources/Splashes/Foregrounds/{splash.foreground}.png", UriKind.Relative));

            foreach (Skin loopSkin in util.GetSkins().Values)
            {
                if(FindName($"{loopSkin.prefix}SplashText") != null)
                    ((System.Windows.Controls.Image)FindName($"{loopSkin.prefix}SplashText")).Source = _text;
                if (FindName($"{loopSkin.prefix}SplashBackground") != null)
                    ((System.Windows.Controls.Image)FindName($"{loopSkin.prefix}SplashBackground")).Source = _background;
                if (FindName($"{loopSkin.prefix}SplashForeground") != null)
                    ((System.Windows.Controls.Image)FindName($"{loopSkin.prefix}SplashForeground")).Source = _foreground;
            }


            if (util.GetOnlineSplashData() != null)
                TryApplyOnlineSpash();
        }

        private void TryApplyOnlineSpash()
        {
            OnlineSplashData onlineSplash = util.GetOnlineSplashData();
            if (util.GetCurrentSplash().seasonal && !onlineSplash.overwriteSeasonals) return;

            // If text exists AND text is allowed AND either it can overwrite, or it can't overwrite but there is no text already anyway
            bool textAllowed = (bool)util.GetSetting("AllowDeveloperSplashText") && (onlineSplash.overwriteText || onlineSplash.emptyText);
            bool imageAllowed = onlineSplash.hasImage && (bool)util.GetSetting("AllowDeveloperSplashImages");

            // If text is ok AND either it doesn't need an image, or it does but there is an image anyway
            if (textAllowed && (!onlineSplash.requireImage || imageAllowed))
            {
                ((System.Windows.Controls.Image)FindName("SplashText")).Source = new BitmapImage(onlineSplash.emptyText ? new Uri($"Resources/Splashes/Texts/empty.png", UriKind.Relative) : new Uri(onlineSplash.textLink));

                if (imageAllowed)
                {
                    ((System.Windows.Controls.Image)FindName("SplashBackground")).Source = new BitmapImage(new Uri(onlineSplash.backgroundLink));
                    ((System.Windows.Controls.Image)FindName("SplashForeground")).Source = new BitmapImage(onlineSplash.emptyForeground ? new Uri($"Resources/Splashes/Foregrounds/empty.png", UriKind.Relative) : new Uri(onlineSplash.foregroundLink));
                }
            }
        }

        private void OnLogoUpdated(object sender, EventArgs e)
        {
            Logo logo = util.GetCurrentLogo();
            BitmapImage logoImage = new BitmapImage(new Uri($"Resources/Logos/{logo.Path}.png", UriKind.Relative));

            foreach (Skin loopSkin in util.GetSkins().Values)
            {
                ((System.Windows.Controls.Image)FindName($"{loopSkin.prefix}Logo")).Source = logoImage;
            }

        }

        private void OnGamePathValidated(object sender, GamePathValidatedEventArgs e)
        {
            if(e.valid)
            {
                PopulateGameVersionDropdown();
                CheckForGameUpdates();
            }
            // TODO: This will probably show on top of Invalid Game Path Dialog when setting path from settings.

        }

        private void PopulateGameVersionDropdown()
        {
            foreach(Skin loopSkin in util.GetSkins().Values)
            {
                ((ComboBox)FindName($"{loopSkin.prefix}GameVersions")).Items.Clear();
                ((ComboBox)FindName($"{loopSkin.prefix}GameVersions")).IsEnabled = false;

                if (Settings.Default.GamePath.Length > 0)
                {
                    foreach (GameVersion loopVersion in util.GetGameVersions().Values)
                    {
                        if (loopVersion.found)
                            ((ComboBox)FindName($"{loopSkin.prefix}GameVersions")).Items.Add(loopVersion.displayName);
                    }
                }

                if (((ComboBox)FindName($"{loopSkin.prefix}GameVersions")).Items.Count > 0)
                {
                    ((ComboBox)FindName($"{loopSkin.prefix}GameVersions")).IsEnabled = true;
                }
            }
        }

        private void OnGameVersionSelected(object sender, GameVersionSelectEventArgs e)
        {
            if (util.GetSelectedGameVersion() == null)
                return;

            //((ComboBox)FindName("GameVersions")).SelectedValue = util.GetSelectedGameVersion().displayName;
            foreach (Skin loopSkin in util.GetSkins().Values)
            {
                ((ComboBox)FindName($"{loopSkin.prefix}GameVersions")).SelectedValue = util.GetSelectedGameVersion().displayName;
                ((TextBlock)FindName($"{loopSkin.prefix}VersionLabel")).Text = e.gameVersion.versionName;

                if (!e.updateCheckDone)
                {
                    ((Button)FindName($"{loopSkin.prefix}Play")).IsEnabled = false;
                    ((TextBlock)FindName($"{loopSkin.prefix}VersionWarning")).Text = "";
                }
                else if (e.upToDate)
                {
                    ((Button)FindName($"{loopSkin.prefix}Play")).IsEnabled = true;
                    ((TextBlock)FindName($"{loopSkin.prefix}VersionWarning")).Text = "";
                }
                else if (!e.updateCheckFailed)
                {
                    ((Button)FindName($"{loopSkin.prefix}Play")).IsEnabled = false;
                    ((TextBlock)FindName($"{loopSkin.prefix}VersionWarning")).Text = "(UPDATE REQUIRED)";
                }
                else if (e.updateCheckDone)
                {
                    ((Button)FindName($"{loopSkin.prefix}Play")).IsEnabled = true;
                    ((TextBlock)FindName($"{loopSkin.prefix}VersionWarning")).Text = "(LIVE VERSION UNKNOWN)";
                }
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);

            Application.Current.Shutdown();
        }
    }
}