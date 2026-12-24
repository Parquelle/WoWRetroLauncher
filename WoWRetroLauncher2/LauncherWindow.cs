using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WoWRetroLauncher2.Properties;

namespace WoWRetroLauncher2
{
    public class LauncherWindow : Window
    {

        private bool hasLoaded;
        public LauncherWindow()
        {
            this.Loaded += OnLoad;
        }

        protected virtual void OnLoad(object sender, RoutedEventArgs e)
        {
            hasLoaded = true;
        }

        protected bool HasLoaded() { return hasLoaded; }

        protected void Close(object sender, EventArgs e)
        {
            Close();
        }

        protected void PlayHoverSound(object sender, EventArgs e)
        {
            if ((bool) LauncherUtils.GetInstance().GetSetting("EnableInterfaceSounds") && hasLoaded) new SoundPlayer(Properties.Resources.Hover).Play();
        }

        protected void PlayLightButtonSound(object sender, EventArgs e)
        {
            if ((bool)LauncherUtils.GetInstance().GetSetting("EnableInterfaceSounds") && hasLoaded) new SoundPlayer(Properties.Resources.ButtonClickLight).Play();
        }

        protected void PlayButtonSound(object sender, EventArgs e)
        {
            if ((bool)LauncherUtils.GetInstance().GetSetting("EnableInterfaceSounds") && hasLoaded) new SoundPlayer(Properties.Resources.ButtonClick).Play();
        }

        protected void ShowDialog(Window dialog, bool muteCloseSound = false)
        {
            if ((bool)LauncherUtils.GetInstance().GetSetting("EnableInterfaceSounds")) new SoundPlayer(Properties.Resources.DialogOpen).Play();
            dialog.Owner = this;
            dialog.ShowDialog();
            if ((bool)LauncherUtils.GetInstance().GetSetting("EnableInterfaceSounds")) new SoundPlayer(Properties.Resources.DialogClose).Play();
        }

        protected void PlayEnterGameSound(object sender, EventArgs e)
        {
            UnmanagedMemoryStream audio = Properties.Resources.Play;
            switch (LauncherUtils.GetInstance().GetSetting("SelectedPlaySound"))
            {
                case "enterworld":
                    audio = Properties.Resources.PlayEnterWorld;
                    break;
                case "vanillainstaller":
                    audio = Properties.Resources.PlayVanillaInstaller;
                    break;
                case "wrathinstaller":
                    audio = Properties.Resources.PlayWrathInstaller;
                    break;
            }
            new SoundPlayer(audio).Play();
        }


        protected void OpenGithub(object sender, RoutedEventArgs e) { OpenLink("https://parquelle.github.io/WoWRetroLauncher"); }
        protected void OpenNews(object sender, RoutedEventArgs e) { OpenLink("https://worldofwarcraft.blizzard.com/en-gb/news"); }
        protected void OpenSupport(object sender, RoutedEventArgs e) { OpenLink("https://battle.net/support"); }
        protected void OpenForums(object sender, RoutedEventArgs e) { OpenLink("https://eu.forums.blizzard.com/en/wow"); }
        protected void OpenArmory(object sender, RoutedEventArgs e) { OpenLink("https://worldofwarcraft.blizzard.com/en-gb/worldsoul/eu/armory"); }

        protected void OpenLink(string link)
        {
            Process process = new Process();
            process.StartInfo.UseShellExecute = true;
            process.StartInfo.FileName = link;
            process.Start();
        }

        protected void OpenInfo(object sender, RoutedEventArgs e)
        {
            ShowDialog(new InfoDialog());
        }

        protected void OnMouseDownHeader(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }

        protected async void ManuallyCheckForSoftwareUpdates(object sender, RoutedEventArgs e)
        {
            CheckForSoftwareUpdates(true);
        }

        protected async void CheckForSoftwareUpdates(bool showUpToDateDialog = false)
        {
            SoftwareUpdateResult result = await LauncherUtils.GetInstance().CheckForSoftwareUpdates();
            switch (result)
            {
                case SoftwareUpdateResult.UpdateAvailable:
                    ShowDialog(new LauncherUpdateAvailableDialog());
                    break;
                case SoftwareUpdateResult.UpToDate:
                    if(showUpToDateDialog)
                        ShowDialog(new LauncherUpdateUnavailableDialog());
                    break;
                case SoftwareUpdateResult.NoConnection:
                    ShowDialog(new NoConnectionWarning());
                    break;
            }
        }

        protected async void CheckForGameUpdates()
        {
            SoftwareUpdateResult result = await LauncherUtils.GetInstance().CheckForGameUpdates();
            switch (result)
            {
                case SoftwareUpdateResult.UpdateAvailable:
                    if (Settings.Default.WarnOnOutdatedGame)
                        ShowDialog(new GameUpdatesAvailableDialog());
                    break;
                case SoftwareUpdateResult.UpToDate:
                    break;

                case SoftwareUpdateResult.NoConnection:
                    ShowDialog(new NoConnectionWarning());
                    break;
            }

            // Do this to reload version label
            //if(LauncherUtils.GetInstance().GetSelectedGameVersion() != null)
                //LauncherUtils.GetInstance().SetGameVersion(LauncherUtils.GetInstance().GetSelectedGameVersion().id);
        }
    }
}
