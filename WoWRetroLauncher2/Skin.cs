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
        private string id;
        private string name;

        private Grid grid;
        private ComboBox versionDropdown;
        private Button playButton;
        private Label[] newsTitles;
        private Image[] newsIcons;
        private TextBlock[][] newsBlocks;

        private BitmapImage newsTitleTexture;
        private Brush newsTitleColor;

        private BitmapImage newsBlizzTitleTexture;
        private Brush newsBlizzTitleColor;

        private Label versionLabel;

        private Image splashBackground;
        private Image splashForeground;
        private Image splashText;

        private bool customTitleBar; // Should not be a boolean, MOP uses another custom titlebar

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
