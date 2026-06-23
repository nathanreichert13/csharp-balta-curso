using System.Reflection.PortableExecutable;
using System.Xml.Serialization;
using System.Linq;

namespace MeuApp.NotificationCOntext
{
    public abstract class Notifiable
    {
        public List<Notification> Notifications { get; set; }

        public Notifiable()
        {
            Notifications = new List<Notification>();
        }
        public void AddNotification(Notification notifications)
        {
            Notifications.Add(notifications);
        }
        public void AddNotifications(Notification notifications)
        {
            Notifications.AddRange(notifications);
        }

        public bool IsInvalid => Notifications.Any();
    }
}