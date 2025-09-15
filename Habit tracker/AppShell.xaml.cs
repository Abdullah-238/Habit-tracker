using Habit_tracker.EditHabit;
using Habit_tracker.Groups;
using Habit_tracker.HabitsGroup;
using Habit_tracker.NewHabit;

namespace Habit_tracker
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            _RegisterPage();

        }

      


        void _RegisterPage()
        {

            Routing.RegisterRoute("GroupHabits", typeof(MyHabitPage));            
            Routing.RegisterRoute("EditGroup", typeof(EditGroup));               
            Routing.RegisterRoute("OpenHabit", typeof(AddUpdateHabit));
            Routing.RegisterRoute("Group", typeof(GroupsPage));


        }
    }
}
