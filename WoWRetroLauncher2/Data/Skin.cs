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
    struct Skin
    {
        public string id;
        public string name;

        public Grid grid;
        public ComboBox versionDropdown;
        public Button playButton;
        public Label[] newsTitles;
        public Image[] newsIcons;
        public TextBlock[][] newsBlocks;

        public BitmapImage newsTitleTexture;
        public Brush newsTitleColor;

        public BitmapImage newsBlizzTitleTexture;
        public Brush newsBlizzTitleColor;

        public Label versionLabel;

        public Image splashBackground;
        public Image splashForeground;
        public Image splashText;

        public bool customTitleBar; // Should not be a boolean, MOP uses another custom titlebar

        /*
         * Link buttons
         * 
         * Banner element
         * Banner texture
         * Banner thumbnail element
         * 
         * Shop element
         */

        public Skin(string id, string name, Window window, string prefix)
        {
            this.name = name;

            grid = (Grid) window.FindName(prefix);

            newsTitles = new Label[3];
            for(int i = 0; i < 3; i++)
            {
                newsTitles[i] = (Label) window.FindName(prefix + "NewsTitle" + (i + 1));
            }
        }
    }
}
