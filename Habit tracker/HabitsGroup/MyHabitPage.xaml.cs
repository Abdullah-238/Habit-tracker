using Habit_tracker.Habit_tacker___SQLite;
using Habit_tracker.Habits;
using System;
using System.Collections.ObjectModel;

namespace Habit_tracker.HabitsGroup;

[QueryProperty("GroupID", "groupId")]

public partial class MyHabitPage : ContentPage
{
    HabitsViewModel viewModel = new HabitsViewModel();

    public int GroupID { get; set; }
    public MyHabitPage()
	{
		InitializeComponent();
	}

   
    private void HabitsPage_Appearing(object sender, EventArgs e)
    {
        if (GroupID > 0)
        {
            viewModel.Load(GroupID);

        }
        else
        {
            viewModel.Load();
        }

        HabitsPage.BindingContext = viewModel;

    }

  
}

