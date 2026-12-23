namespace FinanciasBloco1;

public abstract class Transacao
{
    public int Id {get; private set;}
    public string? Descricao {get; private set;}
    public decimal Valor {get; private set;}
    public DateTime Data {get; private set;}

    protected Transacao(int id, string descricao, decimal valor, DateTime data)
    {
        if (string.IsNullOrEmpty(descricao))
        {
            throw new ArgumentException("A descrição é obrigatória.");
        }
         if (valor <= 0)
        {
            throw new ArgumentException("O valor deve ser maior que zero.");
        }

        Id=id;
        Descricao = descricao;
        Valor = valor;
        Data = data;

    }

    public abstract decimal ObterImpactoNoSaldo();
}

