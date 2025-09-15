using Habit_tracker.Main;

namespace Habit_tracker
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();



            BindingContext = new MainViewModel();

        }


      
        private async void ToolbarItem_Clicked(object sender, EventArgs e)
        {
            await  Shell.Current.GoToAsync($"EditGroup");
        }
    }

}
