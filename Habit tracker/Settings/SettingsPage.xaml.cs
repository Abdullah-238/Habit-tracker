using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using Habit_tracker.Strings;
using System.Text.RegularExpressions;

namespace Habit_tracker.Settings;

public partial class SettingsPage : ContentPage
{
	public SettingsPage()
	{
		InitializeComponent();


        List<string> s = new List<string>();

        s.Add(Habit_tracker.Strings.AppStrings.System_Default);
        s.Add(Habit_tracker.Strings.AppStrings.Dark_Mode);
        s.Add(Habit_tracker.Strings.AppStrings.Light_Mode);

        ThemePicker.ItemsSource = s;

        _LoadMode();

    }


    void _LoadMode()
    {
        string Mode = Preferences.Default.Get("Mode", "");


        switch (Mode)
        {
            case "Default":
                ThemePicker.SelectedIndex = 0;
                break;
            case "Dark":
                ThemePicker.SelectedIndex = 1;
                break;
            case "Light":
                ThemePicker.SelectedIndex = 2;
                break;
            default:
                ThemePicker.SelectedIndex = 0;
                break;
        }
    }

    private async void OnAddGroupClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"EditGroup");
    }


    private async void OnReviewClicked(object sender, EventArgs e)
    {
    }

    public static async void MyToast(string message)
    {
        CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

        ToastDuration duration = ToastDuration.Short;

        double fontSize = 14;

        var toast = Toast.Make(message, duration, fontSize);

        await toast.Show(cancellationTokenSource.Token);

    }

    private async void ThemePicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        switch (ThemePicker.SelectedIndex)
        {
            case 0: 
                {
                    Preferences.Default.Remove("Mode");

                    Application.Current.UserAppTheme = AppTheme.Unspecified;

                    //MyToast(AppStrings.System_Default);

                    Preferences.Default.Set("Mode", "Default");
                }
                break;

            case 1:
                {
                    Preferences.Default.Remove("Mode");

                    Application.Current.UserAppTheme = AppTheme.Dark;

                   // MyToast(AppStrings.DarkMode);

                    Preferences.Default.Set("Mode", "Dark");
                }
                break;

            case 2:
                {
                    Preferences.Default.Remove("Mode");

                    Application.Current.UserAppTheme = AppTheme.Light;

                 //  MyToast(AppStrings.LightMode);

                    Preferences.Default.Set("Mode", "Light");
                }
                break;
        }
    }

    private async void onAddNewGoalsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("OpenHabit");

    }

    private async void OnGroupsClick(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"Group");
    }
}
