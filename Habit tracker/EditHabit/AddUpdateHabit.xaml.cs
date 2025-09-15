using Habit_tracker.NewHabit;
using Habit_tracker.Strings;

namespace Habit_tracker.EditHabit;

[QueryProperty("HabitID", "habitId")]

public partial class AddUpdateHabit : ContentPage
{
    AddNewViewModel viewModel = new AddNewViewModel();

    public int HabitID { get; set; }

    public AddUpdateHabit()
	{
		InitializeComponent();
    }

    private void AddNewHabits_Loaded(object sender, EventArgs e)
    {
        if (HabitID > 0)
        {
            viewModel.Load(HabitID);
            this.Title = AppStrings.Update_goal;
        }
        else
        {
            viewModel.Load();
            DeleteGoal.IsVisible = false;
        }


        BindingContext = viewModel;
    }
}

