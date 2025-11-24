namespace login
{
    public partial class MainPage : ContentPage
    {
        public static string user = string.Empty;
        public static string pass = string.Empty;
        private UserService userService = new UserService();
        public MainPage()
        {
            InitializeComponent();
        }
        private async void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
        {
            await Navigation.PushAsync(new RegisterPage());
        }

        private async void loginbutton_Clicked(object sender, EventArgs e)
        {
            user = username.Text;
            pass = password.Text;
            bool iscorrect = userService.Correct(user, pass);

            if (string.IsNullOrEmpty(username.Text) || string.IsNullOrEmpty(password.Text))
            {
                await DisplayAlert("Error", "Enter both username and password", "OK");
                return;
            }

            if (iscorrect)
            {
                await DisplayAlert("Success!", "Login succeded", "OK");
                await Navigation.PushAsync(new ActualMainPage());
            }

            else
            {
                await DisplayAlert("Error", "Username or password is incorrect", "OK");
            }
        }
    }
}
