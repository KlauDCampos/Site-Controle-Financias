namespace FinanciasBloco1;

public  class Investimento:Transacao
{
    public string? Instituicao {get; private set;}

    public Investimento(int id, string descricao, decimal valor, DateTime data, string instituicao) : base(id,descricao,valor,data)
    {
        Instituicao = instituicao;
    }
    public override decimal ObterImpactoNoSaldo() => 0;
}