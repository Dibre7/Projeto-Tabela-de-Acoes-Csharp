using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

public class Acao
{
    [Key]
    public int Codigo { get; set; }
    public string NomeAcao { get; set; }
    public decimal Preco { get; set; }
}

public class AppDbContext : DbContext
{
    public DbSet<Acao> Acoes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
            .UseSqlite("Data Source=C:\\Users\\gabriel.rodrigues\\source\\repos\\ProjetoAcoes\\ProjetoAcoes\\meubanco.db")
            .EnableSensitiveDataLogging() // Para debug
            .EnableDetailedErrors();     // Para erros detalhados
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            using (var context = new AppDbContext())
            {
                // Forçar a criação do banco e da tabela Acoes
                //context.Database.EnsureCreated();
                Console.WriteLine("Banco de dados e tabela 'Acoes' verificados/criados.");

                // Perguntar ao usuário os dados
                Console.WriteLine("Qual Código você gostaria de adicionar? (número inteiro)");
                if (!int.TryParse(Console.ReadLine(), out int codigo))
                {
                    Console.WriteLine("Código inválido. Use um número inteiro.");
                    return;
                }

                Console.WriteLine("Qual Ação (nome da ação)?");
                string nomeAcao = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(nomeAcao))
                {
                    Console.WriteLine("Nome da ação não pode ser vazio.");
                    return;
                }

                Console.WriteLine("Qual Preço? (use vírgula para decimal, ex: 10,50)");
                if (!decimal.TryParse(Console.ReadLine(), out decimal preco))
                {
                    Console.WriteLine("Preço inválido. Use um número decimal (ex: 10,50).");
                    return;
                }

                // Criar o objeto e inserir no banco
                var novaAcao = new Acao { Codigo = codigo, NomeAcao = nomeAcao, Preco = preco };
                context.Acoes.Add(novaAcao);
                context.SaveChanges();
                Console.WriteLine("Dados inseridos com sucesso!");

                // Exibir a tabela atualizada
                Console.WriteLine("\nTabela Atualizada:");
                Console.WriteLine("Código | Ação | Preço");
                Console.WriteLine("---------------------");

                var acoes = context.Acoes.ToList();
                foreach (var acao in acoes)
                {
                    Console.WriteLine($"{acao.Codigo} | {acao.NomeAcao} | {acao.Preco:C2}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro: {ex.Message}");
            if (ex.InnerException != null)
                Console.WriteLine($"Detalhes: {ex.InnerException.Message}");
        }
    }
}