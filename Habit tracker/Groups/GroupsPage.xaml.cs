namespace Habit_tracker.Groups;

public partial class GroupsPage : ContentPage
{
    GroupsViewModel groupsView = new GroupsViewModel();

    public GroupsPage()
	{
		InitializeComponent();    
    }

    private void HabitsTracker_Loaded(object sender, EventArgs e)
    {

    }

    private void HabitsTracker_Appearing(object sender, EventArgs e)
    {
        groupsView.Load();

        BindingContext = groupsView;
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"EditGroup");
    }

   
}