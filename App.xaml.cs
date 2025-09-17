
using MauiPages.Pages;
using MauiPages.Pages.FlyoutPageDemo;
using MauiPages.Pages.NavPageDemo;
using MauiPages.Pages.TabbedPageDemo;

namespace MauiPages
{
    public partial class App : Application
    {
        [Obsolete]
        public App()
        {
            InitializeComponent();
            //MainPage = new DemoContentPage1();
            //MainPage = new NavContentPage1();

            //var navigationPage = new NavigationPage(new NavContentPage1());
            //navigationPage.BarBackgroundColor = Colors.Firebrick;
            //navigationPage.BarTextColor = Colors.Black;
            //MainPage = new NavigationPage(new NavContentPage1());

            //MainPage = new DemoFlyoutPage();
            MainPage = new DemoTabbedPage();


        }
    }
}