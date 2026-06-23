using System.Net.Http.Headers;
using System.Runtime.CompilerServices;

namespace Exercicios.ContextContent
{
    public class Cliente
    {
        public Cliente(string nome, string cpf)
        {
            Contas = new List<Conta>();
            Nome = nome;
            CPF = cpf;
        }

        public string Nome { get; set; }
        public string CPF { get; set; }
        public List<Conta> Contas { get; set; }

    }
}