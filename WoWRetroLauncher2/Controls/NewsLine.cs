using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static WoWRetroLauncher2.LauncherHyperlink;

namespace WoWRetroLauncher2
{
    /// <summary>
    /// Follow steps 1a or 1b and then 2 to use this custom control in a XAML file.
    ///
    /// Step 1a) Using this custom control in a XAML file that exists in the current project.
    /// Add this XmlNamespace attribute to the root element of the markup file where it is 
    /// to be used:
    ///
    ///     xmlns:MyNamespace="clr-namespace:WoWRetroLauncher2"
    ///
    ///
    /// Step 1b) Using this custom control in a XAML file that exists in a different project.
    /// Add this XmlNamespace attribute to the root element of the markup file where it is 
    /// to be used:
    ///
    ///     xmlns:MyNamespace="clr-namespace:WoWRetroLauncher2;assembly=WoWRetroLauncher2"
    ///
    /// You will also need to add a project reference from the project where the XAML file lives
    /// to this project and Rebuild to avoid compilation errors:
    ///
    ///     Right click on the target project in the Solution Explorer and
    ///     "Add Reference"->"Projects"->[Browse to and select this project]
    ///
    ///
    /// Step 2)
    /// Go ahead and use your control in the XAML file.
    ///
    ///     <MyNamespace:NewsLine/>
    ///
    /// </summary>
    public class NewsLine : Control
    {
        public static readonly DependencyProperty LinkStyleProperty =
            DependencyProperty.Register(
                name: "LinkStyle",
                propertyType: typeof(LinkStyleType),
                ownerType: typeof(NewsLine),
                typeMetadata: new FrameworkPropertyMetadata(
                    defaultValue: LinkStyleType.Normal,
                    flags: FrameworkPropertyMetadataOptions.AffectsRender)
                );

        public LinkStyleType LinkStyle
        {
            get { return (LinkStyleType)GetValue(LinkStyleProperty); }
            set { SetValue(LinkStyleProperty, value); }
        }

        public string Text { get; set; } = "...";
        public string Link { get; set; } = "https://www.worldofwarcraft.com";


        static NewsLine()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(NewsLine), new FrameworkPropertyMetadata(typeof(NewsLine)));
        }
    }

    public enum LinkStyleType
    {
        Normal,
        Blizzard
    }

    public enum HyperlinkStyleType
    {
        Vanilla,
        VanillaBlizzard,
        Wotlk,
        WotlkBlizzard
    }
}
