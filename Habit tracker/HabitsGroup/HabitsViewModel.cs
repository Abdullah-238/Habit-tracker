using Habit_tracker.Habit_tacker___SQLite;
using Habit_tracker.Strings;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Habit_tracker.Habits
{
    public class HabitsViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<HabitDTO> _habits;
        public ObservableCollection<HabitDTO> Habits
        {
            get => _habits;
            set
            {
                _habits = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<HabitDTO> _selectedHabits;
        public ObservableCollection<HabitDTO> SelectedHabits
        {
            get => _selectedHabits;
            set
            {
                _selectedHabits = value;
                OnPropertyChanged();
            }
        }

     
        public List<string> Times { get; set; } = new();

        private DateTime _selectedDate = DateTime.Now.Date;
        public DateTime Date
        {
            get => _selectedDate;
            set
            {
                if (_selectedDate != value)
                {
                    _selectedDate = value;
                    OnPropertyChanged();
                    SelectDate();
                }
            }
        }

        public ICommand DeleteCommand { get; set; }
        public ICommand SetGoalActiveCommand { get; set; }
        public ICommand SetGoalInActiveCommand { get; set; }
        public ICommand AddHabitCommand { get; set; }
        public ICommand OpenHabitCommand { get; set; }
        public ICommand SelectTimeCommand { get; set; }

        public HabitsViewModel()
        {
            AddHabitCommand = new Command(AddNewHabit);
            OpenHabitCommand = new Command<int>(OpenHabit);
            SelectTimeCommand = new Command<string>(SelectTime);
            DeleteCommand = new Command<int?>(DeleteHabit);
            SetGoalActiveCommand = new Command<int>(SetGoalActive);
            SetGoalInActiveCommand = new Command<int>(SetGoalInActive);

            Times.Add(AppStrings.All);
            Times.Add(AppStrings.Year);
            Times.Add(AppStrings.Week);
            Times.Add(AppStrings.Today);
        }

        public void Load(int groupID)
        {
            Habits = new ObservableCollection<HabitDTO>(clsHabitTrackerLite.GetInactiveHabitsByGroupID(groupID));
            SelectedHabits = new ObservableCollection<HabitDTO>(Habits);

        }

        public async void Load()
        {
            Habits = new ObservableCollection<HabitDTO>(clsHabitTrackerLite.GetAllInactiveHabits());
            SelectedHabits = new ObservableCollection<HabitDTO>(Habits);

        }

        private async void DeleteHabit(int? habitID)
        {
            if (habitID == null) return;

            bool confirm = await Application.Current.MainPage.DisplayAlert(AppStrings.Confirm, AppStrings.DeleteHabitMessage, AppStrings.Yes, AppStrings.No);
            if (!confirm) return;

            bool success = clsHabitTrackerLite.DeleteHabit(habitID.Value);
            if (success)
                await Application.Current.MainPage.DisplayAlert(AppStrings.Deleted, AppStrings.HabitDeleted, AppStrings.Ok);
            else
                await Application.Current.MainPage.DisplayAlert(AppStrings.Error, AppStrings.DeleteFailed, AppStrings.Ok);

            Load();
        }

        private async void SetGoalActive(int habitID)
        {
            await clsHabitTrackerLite.SetHabitActiveAsync(habitID);
            Load();
        }

        private async void SetGoalInActive(int habitID)
        {
            await clsHabitTrackerLite.SetHabitInactiveAsync(habitID);
            Load();
        }

        private void SelectDate()
        {
            SelectedHabits = new ObservableCollection<HabitDTO>(
                Habits.Where(x => x.StartDate.Date == Date.Date)
            );
        }

        public  void SelectTime(string date)
        {
            DateTime fromDate = DateTime.Now.Date;
            DateTime endDate;

            Date = fromDate;

            if (date == AppStrings.Today)
            {
                SelectedHabits = new ObservableCollection<HabitDTO>(
                    Habits.Where(x => x.StartDate.Date == fromDate));
            }
            else if (date == AppStrings.Week)
            {
                endDate = DateTime.Now.AddDays(7).Date;
                SelectedHabits = new ObservableCollection<HabitDTO>(
                    Habits.Where(x => x.StartDate.Date <= endDate && x.EndDate.Date >= fromDate));
            }
            else if (date == AppStrings.Year)
            {
                endDate = DateTime.Now.AddYears(1).Date;
                SelectedHabits = new ObservableCollection<HabitDTO>(
                    Habits.Where(x => x.StartDate.Date <= endDate && x.EndDate.Date >= fromDate));
            }
            else if (date == AppStrings.All)
            {
                SelectedHabits = new ObservableCollection<HabitDTO>(Habits);
            }
            else
            {
                SelectedHabits = new ObservableCollection<HabitDTO>(Habits);
            }
        }

        public async void OpenHabit(int habitID)
        {
            await Shell.Current.GoToAsync($"OpenHabit?habitId={habitID}");
        }

        public async void SelectDate(DateTime dateTime)
        {
            Habits = new ObservableCollection<HabitDTO>(await clsHabitTrackerLite.GetHabitsFromDateAsync(dateTime));
        }

        public async void AddNewHabit()
        {
            await Shell.Current.GoToAsync("OpenHabit", true);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
