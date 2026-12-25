using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WoWRetroLauncher2
{
    public class Skin
    {
        public string id;
        public string name;
        public string prefix;

        public Grid grid;
        public ComboBox versionDropdown;
        public Button playButton;
        public StackPanel[] newsPanel;

        public Label versionLabel;

        public Image splashBackground;
        public Image splashForeground;
        public Image splashText;

        public bool customTitleBar; // Should not be a boolean, MOP uses another custom titlebar
        public bool displayMenu;

        /*
         * Link buttons
         * 
         * Banner element
         * Banner texture
         * Banner thumbnail element
         * 
         * Shop element
         */

        public Skin(string id, string name, string prefix)
        {
            this.id = id;
            this.name = name;
            this.prefix = prefix;
        }

        public void Init(Window window)
        {

            grid = (Grid)window.FindName(prefix);
        }
    }
}
