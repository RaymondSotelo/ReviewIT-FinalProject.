namespace ReviewIT
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // We wrap the MainPage in a NavigationPage to enable the 
            // Navigation.PushAsync and PopAsync methods you used in your code.
            // Replace "Student" with whatever default name you'd like to show.
            MainPage = new NavigationPage(new LoginPage());
        
    }
    }
}