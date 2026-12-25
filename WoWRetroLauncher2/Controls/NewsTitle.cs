using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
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

namespace WoWRetroLauncher2
{
    /// <summary>
    /// Follow steps 1a or 1b and then 2 to use this custom control in a XAML file.
    ///
    /// Step 1a) Using this custom control in a XAML file that exists in the current project.
    /// Add this XmlNamespace attribute to the root element of the markup file where it is 
    /// to be used:
    ///
    ///     xmlns:MyNamespace="clr-namespace:WoWRetroLauncher2.Controls"
    ///
    ///
    /// Step 1b) Using this custom control in a XAML file that exists in a different project.
    /// Add this XmlNamespace attribute to the root element of the markup file where it is 
    /// to be used:
    ///
    ///     xmlns:MyNamespace="clr-namespace:WoWRetroLauncher2.Controls;assembly=WoWRetroLauncher2.Controls"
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
    ///     <MyNamespace:NewsTitle/>
    ///
    /// </summary>
    public class NewsTitle : Control
    {

        public static readonly DependencyProperty LinkStyleProperty =
            DependencyProperty.Register(
                name: "LinkStyle",
                propertyType: typeof(LinkStyleType),
                ownerType: typeof(NewsTitle),
                typeMetadata: new FrameworkPropertyMetadata(
                    defaultValue: LinkStyleType.Normal,
                    flags: FrameworkPropertyMetadataOptions.AffectsRender)
                );

        public LinkStyleType LinkStyle
        {
            get { return (LinkStyleType)GetValue(LinkStyleProperty); }
            set { SetValue(LinkStyleProperty, value); }
        }

        public static readonly DependencyProperty TitleSourceProperty =
            DependencyProperty.Register(
                name: "TitleSource",
                propertyType: typeof(string),
                ownerType: typeof(NewsTitle),
                typeMetadata: new FrameworkPropertyMetadata(
                    defaultValue: "/Resources/title.png",
                    flags: FrameworkPropertyMetadataOptions.AffectsRender)
                );

        public string TitleSource
        {
            get { return (string)GetValue(TitleSourceProperty); }
            set { SetValue(TitleSourceProperty, value); }
        }

        public static readonly DependencyProperty TitleColorProperty =
            DependencyProperty.Register(
                name: "TitleColor",
                propertyType: typeof(Brush),
                ownerType: typeof(NewsTitle),
                typeMetadata: new FrameworkPropertyMetadata(
                    defaultValue: new SolidColorBrush(Colors.Black),
                    flags: FrameworkPropertyMetadataOptions.AffectsRender)
                );

        public Brush TitleColor
        {
            get { return (Brush)GetValue(TitleColorProperty); }
            set { SetValue(TitleColorProperty, value); }
        }


        public static readonly DependencyProperty TitleWidthProperty =
            DependencyProperty.Register(
                name: "TitleWidth",
                propertyType: typeof(double),
                ownerType: typeof(NewsTitle),
                typeMetadata: new FrameworkPropertyMetadata(
                    484.0,
                    flags: FrameworkPropertyMetadataOptions.AffectsRender)
                );

        public double TitleWidth
        {
            get { return (double)GetValue(TitleWidthProperty); }
            set { SetValue(TitleWidthProperty, value); }
        }

        public static readonly DependencyProperty TitleHeightProperty =
            DependencyProperty.Register(
                name: "TitleHeight",
                propertyType: typeof(double),
                ownerType: typeof(NewsTitle),
                typeMetadata: new FrameworkPropertyMetadata(
                    36.0,
                    flags: FrameworkPropertyMetadataOptions.AffectsRender)
                );

        public double TitleHeight
        {
            get { return (double)GetValue(TitleHeightProperty); }
            set { SetValue(TitleHeightProperty, value); }
        }

        public static readonly DependencyProperty TitleMarginProperty =
            DependencyProperty.Register(
                name: "TitleMargin",
                propertyType: typeof(Thickness),
                ownerType: typeof(NewsTitle),
                typeMetadata: new FrameworkPropertyMetadata(
                    new Thickness(10, 14, 0, 0),
                    flags: FrameworkPropertyMetadataOptions.AffectsRender)
                );

        public Thickness TitleMargin
        {
            get { return (Thickness)GetValue(TitleMarginProperty); }
            set { SetValue(TitleMarginProperty, value); }
        }

        public static readonly DependencyProperty BackgroundMarginProperty =
            DependencyProperty.Register(
                name: "BackgroundMargin",
                propertyType: typeof(Thickness),
                ownerType: typeof(NewsTitle),
                typeMetadata: new FrameworkPropertyMetadata(
                    new Thickness(0, 0, 0, 0),
                    flags: FrameworkPropertyMetadataOptions.AffectsRender)
                );

        public Thickness BackgroundMargin
        {
            get { return (Thickness)GetValue(BackgroundMarginProperty); }
            set { SetValue(BackgroundMarginProperty, value); }
        }

        public string Title { get; set; } = "News";
        public string IconSource { get; set; } = "Resources/newsicon.png";

        static NewsTitle()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(NewsTitle), new FrameworkPropertyMetadata(typeof(NewsTitle)));
        }
    }
}
