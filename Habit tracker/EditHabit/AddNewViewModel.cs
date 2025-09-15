using Habit_tracker.Habit_tacker___SQLite;
using Habit_tracker.Strings;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Input;


namespace Habit_tracker.NewHabit
{
    public class AddNewViewModel : INotifyPropertyChanged
    {

        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                _isBusy = value;
                OnPropertyChanged();
            }
        }
        public ICommand SaveCommand { get; set; }

        public ICommand SelectColorCommand { get; set; }

        public ICommand DeleteCommand { get; set; }

        public HabitDTO habit { get; set; }

        public List<clsGroup> Groups { get; set; }

        public ObservableCollection<string> Colors { get; set; }

        //public ObservableCollection<string> RingToneList { get; set; }

        //private string _selectedRingTone;
        //public string SelectedRingTone
        //{
        //    get => _selectedRingTone;
        //    set
        //    {
        //        _selectedRingTone = value;
        //        OnPropertyChanged();
        //        if (habit != null)
        //            habit.Ringtone = value;
        //    }
        //}

        private clsGroup _selectedGroup;
        public clsGroup SelectedGroup
        {
            get => _selectedGroup;
            set
            {
                _selectedGroup = value;
                OnPropertyChanged();
                if (habit != null)
                    habit.GroupID = value?.GroupID ?? 0;
            }
        }

        private bool _hasReminder;
        public bool HasReminder
        {
            get => _hasReminder;
            set
            {
                _hasReminder = value;
                OnPropertyChanged();
                habit.HasReminder = value;
            }
        }

        private TimeSpan _reminderTime;
        public TimeSpan ReminderTime
        {
            get => _reminderTime;
            set
            {
                _reminderTime = value;
                OnPropertyChanged();
                habit.ReminderTime = value;
            }
        }

        private string _ringtone;
        public string Ringtone
        {
            get => _ringtone;
            set
            {
                _ringtone = value;
                OnPropertyChanged();
                habit.Ringtone = value;
            }
        }

        private DateTime _startDate;
        public DateTime StartDate
        {
            get => _startDate;
            set
            {
                _startDate = value;
                OnPropertyChanged();
                habit.StartDate = value;
            }
        }

        private DateTime _endDate;
        public DateTime EndDate
        {
            get => _endDate;
            set
            {
                _endDate = value;
                OnPropertyChanged();
                habit.EndDate = value;
            }
        }

        public AddNewViewModel()
        {
            habit = new HabitDTO();
        }

        private void _loadColors()
        {
            Colors = new ObservableCollection<string>
    {
        "#FF6F61", "#6A1B9A", "#00897B", "#F06292",
        "#3949AB", "#5D4037", "#039BE5", "#43A047",
        "#FB8C00", "#8D6E63", "#7B1FA2", "#0288D1"
    };

        }

        private void _fillDate()
        {

            _loadColors();

            SelectedGroup = Groups.ElementAt(1);

            HasReminder = false;
            ReminderTime = TimeSpan.FromHours(9);
            Ringtone = "Default";
            StartDate = DateTime.Today;
            EndDate = DateTime.Today.AddDays(30);
        }

        private void _initializeCommands()
        {
            DeleteCommand = new Command<int?>(DeleteHabit);
            SaveCommand = new Command(SaveHabit);
            SelectColorCommand = new Command<string>(SelectColor);
        }

        private async void _Constraint()
        {
            if (habit == null)
                return;

            if (string.IsNullOrWhiteSpace(habit.Name))
            {
                await Application.Current.MainPage.DisplayAlert("Validation Error", "Please enter a name for the habit.", "OK");
                return;
            }

            if (StartDate > EndDate)
            {
                await Application.Current.MainPage.DisplayAlert("Validation Error", "Start date must be before or equal to end date.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(habit.Color))
            {
                await Application.Current.MainPage.DisplayAlert("Validation Error", "Please choose a color for the habit.", "OK");
                return;
            }

            if (SelectedGroup == null || habit.GroupID == 0)
            {
                await Application.Current.MainPage.DisplayAlert("Validation Error", "Please select a group.", "OK");
                return;
            }

            if (HasReminder && ReminderTime == default)
            {
                await Application.Current.MainPage.DisplayAlert("Validation Error", "Please choose a valid reminder time.", "OK");
                return;
            }
        }

        public void Load(int HabitID)
        {
            habit = clsHabitTrackerLite.GetHabitByHabitID(HabitID);
            OnPropertyChanged(nameof(habit));
            Groups = clsGroupsLite.GetAllGroups();

            _initializeCommands();
            _loadColors();


            //        RingToneList = new ObservableCollection<string>
            //{
            //    "#FF6F61", "#6A1B9A", "#00897B", "#F06292",
            //    "#3949AB", "#5D4037", "#039BE5", "#43A047",
            //    "#FB8C00", "#8D6E63", "#7B1FA2", "#0288D1"
            //};


            SelectedGroup = Groups?.Find(g => g.GroupID == habit.GroupID);

            HasReminder = habit.HasReminder;
            ReminderTime = habit.ReminderTime ?? TimeSpan.FromHours(9);
            Ringtone = habit.Ringtone ?? "Default";
            StartDate = habit.StartDate;
            EndDate = habit.EndDate;
        }

        public void Load()
        {
            habit = new HabitDTO();
            OnPropertyChanged(nameof(habit));
            Groups = clsGroupsLite.GetAllGroups();

            _initializeCommands();
            _fillDate();
        }

        private void SelectColor(string color)
        {
            habit.Color = color;
            OnPropertyChanged(nameof(habit));
        }

        private async void DeleteHabit(int? HabitID)
        {
            try
            {
                bool confirm = await Application.Current.MainPage.DisplayAlert("Confirm", "Are you sure you want to delete this Habit?", "Yes", "No");
                if (!confirm) return;

                bool success = clsHabitTrackerLite.DeleteHabit(HabitID.Value);
                if (success)
                {
                    await Application.Current.MainPage.DisplayAlert("Deleted", "Habit deleted successfully", "OK");
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    await Application.Current.MainPage.DisplayAlert("Error", "Failed to delete Habit", "OK");
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Exception", ex.Message, "OK");
            }
        }

        private async void SaveHabit()
        {

            _Constraint();


            habit.HasReminder = HasReminder;
            habit.ReminderTime = ReminderTime;
            habit.Ringtone = Ringtone;
            habit.StartDate = StartDate;
            habit.EndDate = EndDate;

            if (habit.HasReminder)
            {
                var notifyTime = habit.StartDate.Add(habit.ReminderTime ?? TimeSpan.Zero);

                clsNotification notification = new clsNotification
                {
                    NotificationTitle = habit.Name,
                    NotificationMessage = habit.Description,
                    NotifyTime = notifyTime
                };

                notification.SendNotification(notifyTime.Date, habit.EndDate.Date, habit.ReminderTime);
            }



            bool success;

            if (habit.HabitID == null || habit.HabitID == 0)
            {
                habit.CreatedAt = DateTime.Now;
                success = clsHabitTrackerLite.AddHabit(habit);

                if (success)
                {
                    await Application.Current.MainPage.DisplayAlert("Success", "Habit added successfully", "OK");
                    await Shell.Current.GoToAsync("..");
                }
                else
                    await Application.Current.MainPage.DisplayAlert("Error", "Failed to add habit", "OK");
            }
            else
            {
                success = clsHabitTrackerLite.UpdateHabit(habit);

                if (success)
                    await Application.Current.MainPage.DisplayAlert("Success", "Habit updated successfully", "OK");
                else
                    await Application.Current.MainPage.DisplayAlert("Error", "Failed to update habit", "OK");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
