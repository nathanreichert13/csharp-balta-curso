using MeuApp.SharedContext;

namespace MeuApp.ContentContext
{
      public class Lecture : Base
    {
        public int Ordem { get; set; }
        public string Title { get; set; }
        public int DurationInMinutes { get; set; }
    }
}