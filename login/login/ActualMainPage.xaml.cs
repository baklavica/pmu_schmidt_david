namespace login;

public partial class ActualMainPage : ContentPage
{
	public ActualMainPage()
	{
		InitializeComponent();
	}

    private async void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
    {
		await Navigation.PopToRootAsync();
    }

	private void ShowCredentials()
	{
		showpassword.Text = MainPage.pass;
		showusername.Text = MainPage.user;
	}
    protected override void OnAppearing()
    {
        base.OnAppearing();
		ShowCredentials();
    }
}