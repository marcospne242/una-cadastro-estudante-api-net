using CadastroEstudanteApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CadastroEstudanteApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Representa a tabela de Estudantes no banco de dados
    public DbSet<Estudante> Estudantes { get; set; }
}
