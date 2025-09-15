using Habit_tracker.Services;
using Microsoft.UI;
using Windows.Data.Xml.Dom;
using Windows.UI.Notifications;

namespace Habit_tracker.Platforms.Windows
{
    public class NotificationManagerService : INotificationManagerService
    {
        public event EventHandler NotificationReceived;

        public void SendNotification(string title, string message, DateTime? notifyTime = null)
        {
            ShowWindowsToast(title, message);
        }

        private void ShowWindowsToast(string title, string message)
        {
            var toastXml = ToastNotificationManager.GetTemplateContent(ToastTemplateType.ToastText02);
            var stringElements = toastXml.GetElementsByTagName("text");
            stringElements[0].AppendChild(toastXml.CreateTextNode(title));
            stringElements[1].AppendChild(toastXml.CreateTextNode(message));

            var toast = new ToastNotification(toastXml);
            ToastNotificationManager.CreateToastNotifier("Goals tracker").Show(toast);

            NotificationReceived?.Invoke(this, EventArgs.Empty);
        }

        public void ReceiveNotification(string title, string message)
        {
            ShowWindowsToast(title, message);
        }
    }
}
