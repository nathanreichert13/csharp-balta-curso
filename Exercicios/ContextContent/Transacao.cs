namespace Exercicios.ContextContent
{
    public class Transacao
    {
        public Transacao(string descricao, decimal valor)
        {
            Descricao = descricao;
            Valor = valor;
        }
        public string Descricao { get; set; }
        public decimal Valor { get; set; }
    }
}