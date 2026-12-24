using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
    public partial class NewProfileDialog : LauncherWindow
    {
        private Button saveProfileButton;
        private TextBox profileNameField;
        public NewProfileDialog()
        {
            InitializeComponent();
            profileNameField = (TextBox)FindName("ProfileNameField");
            saveProfileButton = (Button)FindName("SaveProfileButton");
        }

        public void SaveProfile(object sender, EventArgs e)
        {
            if (!ValidateName())
                return;

            string _profileName = profileNameField.Text;
            LauncherUtils.GetInstance().SaveProfile(_profileName, _profileName);

            Close();
        }

        private void OnTextFieldInput(object sender, TextChangedEventArgs e)
        {
            Debug.Print(profileNameField.Text);
            saveProfileButton.IsEnabled = ValidateName();
        }

        private bool ValidateName()
        {
            if (profileNameField.Text.Length < 2)
                return false;

            if (profileNameField.Text.Length > 24)
                return false;

            if (LauncherUtils.GetInstance().GetProfileData().Profiles.FirstOrDefault(x => x.ProfileName.Equals(profileNameField.Text)) != null)
                return false;

            return true;
        }
    }
}
