using System.Data.Common;

namespace FinanciasBloco1;

public class RepositorioEmMemoria : IRepositoriaTransacoes
{
    private readonly List<Transacao> _transacoes = new(); 
    public void Adicionar(Transacao transacao) => _transacoes.Add(transacao);

    public bool Remover(int _id)
    {
       var ind = _transacoes.Find(t=> t.Id == _id);
       if (ind != null)
        {
            _transacoes.Remove(ind);
            return true;
        }
        else
        {
            return false;
        }
    }

    public IReadOnlyList<Transacao> ObterTodas() => _transacoes.AsReadOnly();
}
