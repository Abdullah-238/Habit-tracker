using Habit_tracker.Habit_tacker___SQLite;
using Habit_tracker.Strings;

namespace Habit_tracker.Groups;

[QueryProperty("GroupID", "groupId")]

public partial class EditGroup : ContentPage
{
    GroupsViewModel viewModel ;

    public int GroupID { get; set; }

    public EditGroup()
	{
		InitializeComponent();

        viewModel = new GroupsViewModel();
    }

    private void GroupPage_Loaded(object sender, EventArgs e)
    {
        if (GroupID > 0)
        {
            viewModel.Load(GroupID);
            this.Title = AppStrings.Update_group;
        }
        else
        {
            viewModel.Load();

            this.Title = AppStrings.add_new_group;

            DeleteGroup.IsVisible = false;
        }


        BindingContext = viewModel;


    }
}