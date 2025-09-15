using Microsoft.Extensions.Logging;
using Habit_tracker.Services;
using CommunityToolkit.Maui;
using Habit_tracker.Platforms;

namespace Habit_tracker
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                }).UseMauiCommunityToolkit();


#if ANDROID
            builder.Services.AddTransient<INotificationManagerService, Platforms.Android.NotificationManagerService>();
#elif IOS
            builder.Services.AddTransient<INotificationManagerService, Platforms.iOS.NotificationIOS.NotificationManagerService>();
#elif WINDOWS
            builder.Services.AddTransient<INotificationManagerService, Platforms.Windows.NotificationManagerService>();          
#endif

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}


