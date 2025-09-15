using Habit_tracker.Platforms.Android;
using Habit_tracker.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Habit_tracker
{
    public class clsNotification
    {

        public string NotificationTitle { get; set; }

        public string NotificationMessage { get; set; }

        public DateTime NotifyTime { get; set; }    

        public clsNotification(string notificationTitle, string notificationMessage , DateTime notifyTime)
        {
            this.NotificationTitle = notificationTitle;
            this.NotificationMessage = notificationMessage;
            this.NotifyTime = notifyTime;
        }

        public clsNotification()
        {
            NotificationTitle = "";
            NotificationMessage = "";
            NotifyTime = DateTime.Now;
        }

        public void SendNotification()
        {
            var notificationManager = 
                Application.Current?.MainPage?.Handler?.MauiContext?.Services.GetService<INotificationManagerService>();

          //  notificationManager.SendNotification(NotificationTitle, NotificationMessage, NotifyTime);
            //notificationManager.NotificationReceived += NotificationManager_NotificationReceived;

           // NotificationSQLite.SaveNotificationAsync(this);

        }

        public void SendNotification(DateTime startDate, DateTime endDate, TimeSpan? reminderTime)
        {
            var notificationManager = Application.Current?.MainPage?.Handler?.MauiContext?.Services.GetService<INotificationManagerService>();

            if (notificationManager == null || reminderTime == null)
                return;

            int totalDays = (endDate - startDate).Days + 1;

            for (int i = 0; i < totalDays; i++)
            {
                var date = startDate.AddDays(i).Add(reminderTime.Value);
                notificationManager.SendNotification(NotificationTitle, NotificationMessage, date);
            }
        }



        private void NotificationManager_NotificationReceived(object? sender, EventArgs e)
        {
            
        }
    }
}