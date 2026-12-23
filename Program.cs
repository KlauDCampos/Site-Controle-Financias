namespace FinanciasBloco1;

class Program
{
    static void Main()
    {
        var repositorio = new RepositorioEmMemoria();
        var transacoes = new List<Transacao>
        {
          new Receita(1,"Pix",100m,DateTime.Today),
          new Receita(2, "Salario", 2000m,DateTime.Today),
          new Receita(3, "Bônus", 350m, DateTime.Today),
          new Despesa(4, "Compras Supermercado", 450m, DateTime.Today, "Alimentação"),
          new Despesa(5, "Test", 100m, DateTime.Today, "Alguma coisa"),
          new Despesa(6, "teste2", 400m, DateTime.Today,"Carro"),
          new Despesa(7, "teste3", 500m, DateTime.Today,"Motor"),
          new Investimento(8,"Bolsa de Valores", 100m, DateTime.Today, "NuBank")
        };

        foreach (Transacao v in transacoes)
        {
            repositorio.Adicionar(v);
        }

        decimal saldo = 0;
        foreach(var s in repositorio.ObterTodas())
        {
            Console.WriteLine($"{s.GetType().Name}: {s.Descricao} - R$ {s.Valor}");
            saldo += s.ObterImpactoNoSaldo();
        }
        Console.WriteLine($"Saldo Total: {saldo:C}");
        Console.WriteLine(repositorio.Remover(2));
        Console.WriteLine(repositorio.Remover(99));
    }
}