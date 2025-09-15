using Habit_tracker.Habit_tacker___SQLite;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Habit_tracker.DashBoard
{
    internal class DashboardViewModel : INotifyPropertyChanged
    {

        public event PropertyChangedEventHandler PropertyChanged;

        public ICommand OpenHabitCommand { get; set; }

        public ICommand AddHabitCommand { get; set; }

        public ObservableCollection<HabitDTO> _habits { get; set; }

        public ObservableCollection<HabitDTO> habits
        {
            get => _habits;
            set
            {
                _habits = value;
                OnPropertyChanged(nameof(habits));

            }
        }

        public int TotalHabits { get; set; }
        public int CompletedHabits { get; set; }

        public float CompletionRate
        {
            get
            {
                return TotalHabits == 0 ? 0 : (float)CompletedHabits / TotalHabits;
            }
         
        }

        public float CompletePercent
        {
            get
            {
                return CompletionRate * 100;
            }

        }

        public DashboardViewModel()
        {
            LoadData();
        }

        public async void AddNewHabit()
        {
            await Shell.Current.GoToAsync("OpenHabit");

        }
        public void LoadData()
        {

            habits = new ObservableCollection<HabitDTO>(clsHabitTrackerLite.GetHabitsForToday());

            TotalHabits = clsHabitTrackerLite.GetTotalHabitsCount();

            CompletedHabits = clsHabitTrackerLite.GetActiveHabitsCount();

            OpenHabitCommand = new Command<int?>(OpenHabit);

            AddHabitCommand = new Command(AddNewHabit);

        }

        public async void OpenHabit(int? habitID)
        {
            if (habitID != null)
            {
                await Shell.Current.GoToAsync($"OpenHabit?habitId={habitID}",true);

            }
        }

        private void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

    }
}
