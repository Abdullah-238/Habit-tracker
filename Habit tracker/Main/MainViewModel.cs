using Habit_tracker.Habit_tacker___SQLite;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Habit_tracker.Habits;
namespace Habit_tracker.Main
{
    class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
        public ICommand SelectItem { get; set; }

        public ObservableCollection<clsGroup> GoalAspects { get; set; }

        public MainViewModel()
        {
            GoalAspects = new ObservableCollection<clsGroup>(clsGroupsLite.GetAllGroups());

            SelectItem = new Command<int?>(OnGoalSelected);
        }

        private async void OnGoalSelected(int? GroupID)
        {

            if (GroupID != null)
            {
                await Shell.Current.GoToAsync($"GroupHabits?groupId={GroupID}");
            }
        }


       //private async void OnGoalSelected(int GroupID)
       //{
       //
       //    IsBusy = true;
       //
       //    await Task.Delay(10);
       //
       //    await Application.Current.MainPage.Navigation.PushAsync(new Habits.Habits(GroupID));
       //
       //
       //    if (GroupID != null)
       //    {
       //
       //        //  await AppShell.Current.GoToAsync($"Stores?categoryName={CategoryName}");
       //
       //        //await Application.Current.MainPage.Navigation.PushAsync(new Habits.Habits(GroupID));
       //    }
       //
       //    IsBusy = false;
       //}
    }

}
