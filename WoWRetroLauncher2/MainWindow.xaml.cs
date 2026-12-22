using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Media;
using System.Net.Http;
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

        private Dictionary<string, Skin> skins;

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
            AssignDropdown("GameVersions", OnVersionSelect);

            ((Grid)FindName("Titlebar")).MouseDown += OnMouseDownHeader;


            ((Grid)FindName("Vanilla")).Visibility = Visibility.Visible;
            ((Grid)FindName("Wotlk")).Visibility = Visibility.Collapsed;
            ((Grid)FindName("Titlebar")).Visibility = Visibility.Collapsed;
            //WindowStyle = WindowStyle.None;



            util.GamePathValidatedEvent += OnGamePathValidated;
            util.GameVersionSelectEvent += OnGameVersionSelected;
            util.SplashUpdatedEvent += OnSplashUpdated;
            util.OnlineSplashDownloadedEvent += OnSplashUpdated;
            util.LogoUpdatedEvent += OnLogoUpdated;


            skins = new Dictionary<string, Skin> {
                { "vanilla", new Skin("vanilla", "Vanilla", this, "") }
             };

            if (Settings.Default.randomSplashes)
                util.SetRandomSplash();
            else
                util.SetSplashFromId(Settings.Default.selectedSplash);
            util.SetLogoFromId(Settings.Default.selectedLogo);

            if (!util.ValidateGamePath(Settings.Default.gamepath))
                ShowDialog(new MissingGamePathDialog());

            LoadNewsData();
        }

        private async void LoadNewsData()
        {
            bool result = await util.DownloadNewsData();

            if(result)
            {
                ((Label)FindName("NewsStatus")).Visibility= Visibility.Collapsed;

                NewsDataCollection officialCollection = util.GetNewsData()["official"];
                NewsDataCollection blizzCollection = util.GetNewsData()["blizztracker"];
                NewsDataCollection wowheadCollection = util.GetNewsData()["wowhead"];

                int section1 = 5;
                int section2 = 3;
                int section3 = 4;


                RenderNewsLine(officialCollection, section1);
                RenderNewsLine(blizzCollection, section2);
                RenderNewsLine(wowheadCollection, section3);
            } else
            {
                ((Label)FindName("NewsStatus")).Content = "Could not load news";
            }

            /*
            foreach (NewsDataCollection loopCollection in util.GetNewsData().Values)
            {
                if(result && loopCollection.sourceType == NewsDataType.Official)
                {
                    for (int i = 0; i < loopCollection.newsElements.Length; i++)
                    {
                        if ((TextBlock)FindName($"News{i}") != null)
                        {
                            Hyperlink hyperLink = new Hyperlink();
                            hyperLink.NavigateUri = new Uri(loopCollection.newsElements[i].link);
                            hyperLink.Inlines.Add(loopCollection.newsElements[i].title);
                            hyperLink.RequestNavigate += OnHyperlinkClick;
                            //hyperLink.Style = FindResource("WotlkLink") as Style;                       // Only for WOTLK
                            ((TextBlock)FindName($"News{i}")).Text = "";
                            ((TextBlock)FindName($"News{i}")).Inlines.Add(hyperLink);
                        }
                    }
                }
            }*/
        }

        public void RenderNewsLine(NewsDataCollection collection, int lines)
        {
            NewsTitle header = new NewsTitle();
            header.Title = collection.title;
            if(Settings.Default.newsIconStyle.Equals("forums"))
                header.IconSource = collection.iconPath;
            else
                header.IconSource = collection.iconPathSquare;
            ((StackPanel)FindName("NewsPanel")).Children.Add(header);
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
                    ((StackPanel)FindName("NewsPanel")).Children.Add(new Separator());
                ((StackPanel)FindName("NewsPanel")).Children.Add(line);
                //hyperLink.NavigateUri = new Uri(officialCollection.newsElements[i].link);
                //hyperLink.RequestNavigate += OnHyperlinkClick;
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

        private void OpenSettings(object sender, RoutedEventArgs e)
        {
            LauncherSettingsWindow window = new LauncherSettingsWindow();
            window.Owner = this;
            window.ShowDialog();

            if (Settings.Default.interfaceSounds) new SoundPlayer(Properties.Resources.SettingsClose).Play();
        }

        private void EnterGame(object sender, RoutedEventArgs e)
        {
            if (Environment.TickCount - lastPlay < 5000)
                return;

            if (Settings.Default.playSound) new SoundPlayer(Properties.Resources.Play).Play();
            lastPlay = Environment.TickCount;

            Process game = new Process();
            game.StartInfo.FileName = $"{Settings.Default.gamepath}/{util.GetSelectedGameVersion().id}/{util.GetSelectedGameVersion().executableName}";
            game.Start();

            this.WindowState = WindowState.Minimized;
        }

        private void OpenBnet(object sender, RoutedEventArgs e)
        {
            Process bnet = new Process();
            bnet.StartInfo.FileName = $"{Settings.Default.gamepath}/World of Warcraft Launcher.exe";
            bnet.Start();
        }

        private void OnSplashUpdated(object sender, EventArgs e)
        {
            Splash splash = util.GetCurrentSplash();

            ((System.Windows.Controls.Image)FindName("SplashText")).Source = new BitmapImage(new Uri($"Resources/Splashes/Texts/{splash.text}.png", UriKind.Relative));
            ((System.Windows.Controls.Image)FindName("SplashBackground")).Source = new BitmapImage(new Uri($"Resources/Splashes/Backgrounds/{splash.background}.png", UriKind.Relative));
            ((System.Windows.Controls.Image)FindName("SplashForeground")).Source = new BitmapImage(new Uri($"Resources/Splashes/Foregrounds/{splash.foreground}.png", UriKind.Relative));

            if(util.GetOnlineSplashData() != null)
                TryApplyOnlineSpash();
        }

        private void TryApplyOnlineSpash()
        {
            OnlineSplashData onlineSplash = util.GetOnlineSplashData();
            if (util.GetCurrentSplash().seasonal && !onlineSplash.overwriteSeasonals) return;

            // If text exists AND text is allowed AND either it can overwrite, or it can't overwrite but there is no text already anyway
            bool textAllowed = Settings.Default.allowDeveloperSplashText && (onlineSplash.overwriteText || onlineSplash.emptyText);
            bool imageAllowed = onlineSplash.hasImage && Settings.Default.allowDeveloperSplashImages;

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

            ((System.Windows.Controls.Image)FindName("Logo")).Source = new BitmapImage(new Uri($"Resources/Logos/{logo.Path}.png", UriKind.Relative));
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
            ((ComboBox)FindName("GameVersions")).Items.Clear();
            ((ComboBox)FindName("GameVersions")).IsEnabled = false;

            if (Settings.Default.gamepath.Length > 0)
            {
                foreach (GameVersion loopVersion in util.GetGameVersions().Values)
                {
                    ((ComboBox)FindName("GameVersions")).Items.Add(loopVersion.displayName);
                }
            }

            if (((ComboBox)FindName("GameVersions")).Items.Count > 0)
            {
                ((ComboBox)FindName("GameVersions")).IsEnabled = true;

                if (Settings.Default.version.Length > 0)
                {
                    // If saved version exists, and if dropdown contains the displayname of the existing version
                    string _savedVersionId = Settings.Default.version;
                    if (util.GetGameVersions().ContainsKey(_savedVersionId) && ((ComboBox)FindName("GameVersions")).Items.Contains(util.GetGameVersions()[_savedVersionId].displayName))
                    {
                        util.SetGameVersion(_savedVersionId);
                    }
                }
            }
        }

        private void OnGameVersionSelected(object sender, GameVersionSelectEventArgs e)
        {
            if (util.GetSelectedGameVersion() == null)
                return;
            ((ComboBox)FindName("GameVersions")).SelectedValue = util.GetSelectedGameVersion().displayName;
            ((TextBlock)FindName("VersionLabel")).Text = e.gameVersion.versionName;

            if(!e.updateCheckDone)
            {
                ((Button)FindName("Play")).IsEnabled = false;
                ((TextBlock)FindName("VersionWarning")).Text = "";
            }
            else if (e.upToDate)
            {
                ((Button)FindName("Play")).IsEnabled = true;
                ((TextBlock)FindName("VersionWarning")).Text = "";
            }
            else if(!e.updateCheckFailed)
            {
                ((Button)FindName("Play")).IsEnabled = false;
                ((TextBlock)FindName("VersionWarning")).Text = "(UPDATE REQUIRED)";
            } else if(e.updateCheckDone)
            {
                ((Button)FindName("Play")).IsEnabled = true;
                ((TextBlock)FindName("VersionWarning")).Text = "(LIVE VERSION UNKNOWN)";
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);

            Application.Current.Shutdown();
        }
    }
}