using Exercicios.ContextContent;
using Exercicios.ContextContent.Enums;

namespace Exercicios
{
    public class Program
    {
        static void Main(string[] args)
        {
            // Cliente 1
            var conta1 = new Conta(12, 500, ETipoConta.Poupanca);
            var conta2 = new Conta(14, 2000, ETipoConta.Corrente);
            var cliente1 = new Cliente("Joao", "12345");
            conta1.Depositar(200);
            conta1.Sacar(100);
            conta2.Depositar(500);
            conta2.Sacar(300);
            cliente1.Contas.Add(conta1);
            cliente1.Contas.Add(conta2);

            // Cliente 2
            var conta3 = new Conta(21, 1000, ETipoConta.Poupanca);
            var conta4 = new Conta(22, 3000, ETipoConta.Corrente);
            var cliente2 = new Cliente("Maria", "67890");
            conta3.Depositar(400);
            conta3.Sacar(200);
            conta4.Depositar(1000);
            conta4.Sacar(500);
            cliente2.Contas.Add(conta3);
            cliente2.Contas.Add(conta4);

            // lista de clientes
            var clientes = new List<Cliente>();
            clientes.Add(cliente1);
            clientes.Add(cliente2);

            // imprime tudo
            Console.WriteLine("=== TODOS OS CLIENTES ===");
            foreach (var cliente in clientes)
            {
                Console.WriteLine($"Cliente: {cliente.Nome}");
                foreach (var conta in cliente.Contas)
                {
                    Console.WriteLine($"  Conta {conta.NumeroConta} - {conta.TipoConta} - Saldo: R${conta.Saldo}");
                    foreach (var transacao in conta.Transacoes)
                    {
                        Console.WriteLine($"    - {transacao.Descricao}: R${transacao.Valor}");
                    }
                }
            }

            // filtra só poupança
            Console.WriteLine("\n=== CONTAS POUPANÇA ===");
            foreach (var cliente in clientes)
            {
                foreach (var conta in cliente.Contas.Where(x => x.TipoConta == ETipoConta.Poupanca))
                {
                    Console.WriteLine($"  {cliente.Nome} - Conta {conta.NumeroConta} - Saldo: R${conta.Saldo}");
                }
            }
        }
    }
}