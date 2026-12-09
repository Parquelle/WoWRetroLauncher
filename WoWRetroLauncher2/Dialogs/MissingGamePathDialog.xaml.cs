using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WoWRetroLauncher2
{
    /// <summary>
    /// Interaction logic for InvalidGamePathDialog.xaml
    /// </summary>
    public partial class MissingGamePathDialog : Window
    {
        public MissingGamePathDialog()
        {
            InitializeComponent();
        }

        public void Close(object sender, EventArgs e)
        {
            Close();
        }

        private void PlayHoverSound(object sender, MouseEventArgs e)
        {
            if (Properties.Settings.Default.interfaceSounds) new SoundPlayer(Properties.Resources.Hover).Play();
        }

        public void LoadDatapath(object sender, EventArgs e)
        {
            OpenFolderDialog dialog = new OpenFolderDialog();
            var result = dialog.ShowDialog();
            if (result.ToString().Equals("True"))
            {
                bool _anyGameFound = false;
                string _path = dialog.FolderName;
                foreach (string loopVersion in MainWindow.GetInstance().GetGameVersions().Keys)
                {
                    string _executable = "Wow.exe";
                    if (loopVersion.Contains("_ptr_") && loopVersion.Contains("_classic_")) _executable = "WowClassicT.exe";
                    else if (loopVersion.Contains("_ptr_")) _executable = "WowT.exe";
                    else if (loopVersion.Contains("_classic_")) _executable = "WowClassic.exe";

                    if (File.Exists($"{_path}/{loopVersion}/{_executable}"))
                    {
                        _anyGameFound = true;
                        break;
                    }
                }

                if (_anyGameFound)
                {
                    ((TextBox)FindName("DatapathField")).Text = _path;
                    Properties.Settings.Default.gamepath = _path;
                    Properties.Settings.Default.Save();
                }
                else
                {
                    if (Properties.Settings.Default.interfaceSounds) new SoundPlayer(Properties.Resources.DialogError).Play();
                    var errorDialog = new InvalidGamePathDialog();
                    errorDialog.Owner = this;
                    errorDialog.ShowDialog();

                    if (Properties.Settings.Default.interfaceSounds) new SoundPlayer(Properties.Resources.DialogClose).Play();
                }
            }
        }
    }
}
