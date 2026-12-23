namespace FinanciasBloco1;

public interface IRepositoriaTransacoes
{
  void Adicionar(Transacao transacao);
  bool Remover(int id);
  IReadOnlyList<Transacao> ObterTodas();  
} 
