using System.Runtime.CompilerServices;
using Exercicios.ContextContent.Enums;

namespace Exercicios.ContextContent
{
    public class Conta
    {
        public Conta(int numeroConta, decimal saldo, ETipoConta tipoConta)
        {
            Transacoes = new List<Transacao>();
            NumeroConta = numeroConta;
            Saldo = saldo;
            TipoConta = tipoConta;
        }
        public int NumeroConta { get; set; }
        public decimal Saldo { get; set; }
        public ETipoConta TipoConta { get; set; }
        public List<Transacao> Transacoes { get; set; }

        public void Depositar(decimal valor)
        {
            if (valor <= 0)
            {
                throw new Exception("Valor não pode ser adicionado a conta, adicione um valor maior que zero");
            }
            Saldo += valor;
            var transacao = new Transacao("Deposito", valor);
            Transacoes.Add(transacao);                 

        }

        public void Sacar(decimal valor)
        {
            if (Saldo < valor)
            {
                throw new Exception("Valor não pode ser sacado, saque um valor que voce possua na conta");
            }
            var saldoRestante = Saldo - valor;
            var transacao = new Transacao("Saque", valor);
            Transacoes.Add(transacao);
        }

    }
}