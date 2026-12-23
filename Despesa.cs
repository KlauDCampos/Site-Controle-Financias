namespace FinanciasBloco1;

public class Despesa : Transacao
{
    public string? Categoria {get; private set;}
    public Despesa(int id, string descricao, decimal valor, DateTime data, string categoria) : base(id, descricao, valor, data)
    {
        Categoria = categoria;
    }

    public override decimal ObterImpactoNoSaldo() => -Valor;
}
