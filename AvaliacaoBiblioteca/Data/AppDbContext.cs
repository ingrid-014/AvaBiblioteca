using AvaliacaoBiblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace AvaliacaoBiblioteca.Data
{
    public class AppDbContext : DbContext
    {


        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Livro> Livros { get; set; }

    }
}
        

