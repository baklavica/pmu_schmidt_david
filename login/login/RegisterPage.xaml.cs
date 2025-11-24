namespace login;

public partial class RegisterPage : ContentPage
{
    private UserService userService = new UserService();
	public RegisterPage()
	{
		InitializeComponent();
	}

    private async void signupbutton_Clicked(object sender, EventArgs e)
    {
        string user = newusername.Text;
        string pass = newpassword.Text;
        bool didCreate = false;

        if (newpassword.Text.Length < 8) { await DisplayAlert("Error", "Password lenght must be or exceed 8 characters", "OK"); return;  }
        else if(newpasswordcheck.Text.Length < 8) { await DisplayAlert("Error", "Password lenght must be or exceed 8 characters", "OK"); return; }
        else if ((newpassword.Text == newpasswordcheck.Text) && (newpassword.Text.Length == newpasswordcheck.Text.Length))
        {
            didCreate = userService.AddUser(user, pass);
        }
        if (string.IsNullOrEmpty(newusername.Text) || string.IsNullOrEmpty(newpassword.Text))
        {
            await DisplayAlert("Error", "Enter both username and password", "OK");
        }
        if(newpassword.Text != newpasswordcheck.Text)
        {
            await DisplayAlert("Error", "Passwords don't match", "OK");
            return;
        }
        else if (didCreate)
        {
            await DisplayAlert("Success!", "Account created", "OK");
            await Navigation.PopToRootAsync();
        }
        else
        {
            await DisplayAlert("Error", "Username already exists", "OK");
        }
    }

    private async void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
    {
        await Navigation.PopAsync();
    }
}