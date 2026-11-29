namespace CouchContestant.Pages;

public partial class SplashPage : ContentPage
{
	public SplashPage()
	{
		InitializeComponent();
	}

    private void ContentPage_Loaded(object sender, EventArgs e)
    {
        Shell.Current.Navigation.PushAsync(new BoardPage(1));
    }
}