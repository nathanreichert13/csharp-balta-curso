using MeuApp.ContentContext;
using MeuApp.SubscriptionContext;

namespace MeuApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var articles = new List<Article>
            {
                new Article("Fundamentos da Programação Orientada a Objetos", "artigos/fundamentos-poo"),
                new Article("Princípios SOLID na Prática", "artigos/principios-solid")
            };

            var courseOop = new Course("Fundamentos de Orientação a Objetos", "cursos/fundamentos-poo");
            var courseCsharp = new Course("C# do Zero ao Avançado", "cursos/csharp");
            var courseAspNet = new Course("Desenvolvimento Web com ASP.NET", "cursos/aspnet");

            var courses = new List<Course>
            {
                courseOop,
                courseCsharp,
                courseAspNet
            };

            var careerDotnet = new Career("Desenvolvedor .NET", "carreiras/desenvolvedor-dotnet");

            careerDotnet.Items.Add(new CareerItem(1, "Comece por Orientação a Objetos", "Aprenda os conceitos fundamentais de classes, objetos, herança e encapsulamento.", courseOop));

            careerDotnet.Items.Add(new CareerItem(2, "Domine a Linguagem C#", "Entenda os recursos da linguagem e boas práticas de desenvolvimento.", courseCsharp));

            careerDotnet.Items.Add(new CareerItem(3, "Desenvolvimento Web com ASP.NET", "Construa APIs REST e aplicações modernas utilizando .NET.", courseAspNet));

            var careers = new List<Career>
            {
                careerDotnet
            };

            foreach (var career in careers)
            {
                Console.WriteLine(career.Title);

                foreach (var item in career.Items.OrderBy(x => x.Order))
                {
                    Console.WriteLine($"{item.Order}. {item.Title}");
                }
            }

            var paypalSubscription = new PaypalSubscription();
            var student = new Student();

            student.CreateSubscription(paypalSubscription);
        }
    }
}