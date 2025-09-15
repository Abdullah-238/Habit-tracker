using Habit_tracker.Habit_tacker___SQLite;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Habit_tracker.Groups
{
    class GroupsViewModel : INotifyPropertyChanged
    {


        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set { _isBusy = value; OnPropertyChanged(); }
        }

        private clsGroup _group = new clsGroup();
        public clsGroup Group
        {
            get => _group;
            set { _group = value; OnPropertyChanged(); }
        }

        public ObservableCollection<clsGroup> Groups { get; set; } = new();
        public ObservableCollection<string> Colors { get; set; } = new();

        // Commands
        public ICommand SaveCommand { get; set; }

        public ICommand DeleteCommand { get; set; }

        public ICommand DeleteOutCommand { get; set; }
        public ICommand OpenGroupCommand { get; set; }
        public ICommand SelectColorCommand { get; set; }
        public ICommand UploadPhotoCommand { get; set; }

        public GroupsViewModel()
        {
            InitializeCommands();
        }

        private void InitializeCommands()
        {
            SaveCommand = new Command(SaveGroup);
            OpenGroupCommand = new Command<clsGroup>(OpenGroup);
            SelectColorCommand = new Command<string>(SelectColor);
            UploadPhotoCommand = new Command(UploadPhoto);
            DeleteOutCommand = new Command<int>(DeleteGroupOut);
            DeleteCommand = new Command(DeleteGroup);

        }


        public async void Load(int groupID)
        {
            IsBusy = true;

            Group = await clsGroupsLite.FindGroupByIDAsync(groupID);
            LoadColors();

            IsBusy = false;
        }

        public void Load()
        {
            Groups = new ObservableCollection<clsGroup>(clsGroupsLite.GetAllGroups());
            Group = new clsGroup();
            LoadColors();

            OnPropertyChanged(nameof(Groups));
        }

        private void LoadColors()
        {
            Colors = new ObservableCollection<string>
            {
                "#FF6F61", "#6A1B9A", "#00897B", "#F06292",
                "#3949AB", "#5D4037", "#039BE5", "#43A047",
                "#FB8C00", "#8D6E63", "#7B1FA2", "#0288D1"
            };
        }

        private void SelectColor(string color)
        {
            Group.Color = color;
            OnPropertyChanged(nameof(Group));
        }

        private async void UploadPhoto()
        {
            try
            {
                var result = await FilePicker.PickAsync(new PickOptions
                {
                    PickerTitle = "Select an image",
                    FileTypes = FilePickerFileType.Images
                });

                if (result != null)
                {
                    string filePath = result.FullPath;
                    string newFilePath = Path.Combine(FileSystem.AppDataDirectory, Path.GetFileName(filePath));
                    File.Copy(filePath, newFilePath, overwrite: true);
                    Group.Icon = newFilePath;
                    OnPropertyChanged(nameof(Group));
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", $"Image error: {ex.Message}", "OK");
            }
        }

        private async void SaveGroup()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Group.Title))
                {
                    await Application.Current.MainPage.DisplayAlert("Validation Error", "Please enter a group title.", "OK");
                    return;
                }

                if (string.IsNullOrWhiteSpace(Group.Color))
                {
                    await Application.Current.MainPage.DisplayAlert("Validation Error", "Please select a group color.", "OK");
                    return;
                }

                if (string.IsNullOrWhiteSpace(Group.Icon))
                {
                    bool proceed = await Application.Current.MainPage.DisplayAlert("No Icon", "No group icon selected. Do you want to continue?", "Yes", "No");
                    if (!proceed)
                        return;
                }

                bool success = false;

                if (Group.GroupID == null)
                {
                    success = clsGroupsLite.AddGroup(Group);
                    if (success)
                    {
                        await Application.Current.MainPage.DisplayAlert("Success", "Group added successfully", "OK");
                        await Shell.Current.GoToAsync("..");
                    }
                    else
                    {
                        await Application.Current.MainPage.DisplayAlert("Error", "Failed to add group", "OK");
                    }
                }
                else
                {
                    success = clsGroupsLite.UpdateGroup(Group);
                    if (success)
                    {
                        await Application.Current.MainPage.DisplayAlert("Success", "Group updated successfully", "OK");
                        await Shell.Current.GoToAsync("..");
                    }
                    else
                    {
                        await Application.Current.MainPage.DisplayAlert("Error", "Failed to update group", "OK");
                    }
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Exception", $"Unexpected error: {ex.Message}", "OK");
            }
        }


        private async void DeleteGroup()
        {
            try
            {
                bool confirm = await Application.Current.MainPage.DisplayAlert("Confirm", "Are you sure you want to delete this group?", "Yes", "No");
                if (!confirm) return;

                bool success = clsGroupsLite.DeleteGroup(Group.GroupID.Value);
                if (success)
                {
                    await Application.Current.MainPage.DisplayAlert("Deleted", "Group deleted successfully", "OK");
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    await Application.Current.MainPage.DisplayAlert("Error", "Failed to delete group", "OK");
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Exception", ex.Message, "OK");
            }

            Groups = new ObservableCollection<clsGroup>(clsGroupsLite.GetAllGroups());

        }

        private async void DeleteGroupOut(int GroupID)
        {
            try
            {
                bool confirm = await Application.Current.MainPage.DisplayAlert("Confirm", "Are you sure you want to delete this group?", "Yes", "No");
                if (!confirm) return;

                bool success = clsGroupsLite.DeleteGroup(GroupID);
                if (success)
                {
                    await Application.Current.MainPage.DisplayAlert("Deleted", "Group deleted successfully", "OK");
                }
                else
                {
                    await Application.Current.MainPage.DisplayAlert("Error", "Failed to delete group", "OK");
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Exception", ex.Message, "OK");
            }

            Groups = new ObservableCollection<clsGroup>(clsGroupsLite.GetAllGroups());
            OnPropertyChanged(nameof(Groups));


        }

        private async void OpenGroup(clsGroup group)
        {
            if (group.GroupID != null)
            {
                await Shell.Current.GoToAsync($"EditGroup?groupId={group.GroupID.Value}",true);


            }
        }
    }
}
