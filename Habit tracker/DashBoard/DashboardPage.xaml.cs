namespace Habit_tracker.DashBoard;

public partial class DashboardPage : ContentPage
{
    DashboardViewModel Dash; 

    public DashboardPage()
	{
		InitializeComponent();

        _CheckPermissions();
    }

    async void _CheckPermissions()
    {
        PermissionStatus status = await Permissions.CheckStatusAsync<Permissions.PostNotifications>();

        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.PostNotifications>();
        }

    }

    private void Dashboard_Appearing(object sender, EventArgs e)
    {
        Dash = new DashboardViewModel();

        BindingContext = Dash;
    }
}