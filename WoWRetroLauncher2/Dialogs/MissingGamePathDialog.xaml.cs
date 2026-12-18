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
    public partial class MissingGamePathDialog : LauncherWindow
    {
        public MissingGamePathDialog()
        {
            InitializeComponent();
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
    }
}
