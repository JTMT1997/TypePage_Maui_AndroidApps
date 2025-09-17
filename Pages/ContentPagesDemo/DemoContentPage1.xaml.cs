
namespace MauiPages.Pages;

public partial class DemoContentPage1 : ContentPage
{
    public DemoContentPage1()
    {
        InitializeComponent();
    }



    private async void ContentPage2Button_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new DemoContentPage2());
    }

    //private  void contentPage2Button_Clicked(object sender, EventArgs e)
    //{
    //     Navigation.PushModalAsync(new DemoContentPage2());
    //}
}