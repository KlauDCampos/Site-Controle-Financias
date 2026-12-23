namespace FinanciasBloco1;

public class Receita : Transacao
{
  public Receita(int id, string descricao, decimal valor, DateTime data) : base(id,descricao,valor,data){}

    public override decimal ObterImpactoNoSaldo() => Valor;
}
