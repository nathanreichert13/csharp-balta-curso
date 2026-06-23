using MeuApp.NotificationCOntext;

namespace MeuApp.ContentContext
{
    public abstract class Content : Notifiable
    {
        public Content(string title, string url)
        {
            Id = Guid.NewGuid();
            Title = title;
            Url = url;
        }
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
    }
}