
using Filmes_MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace FILMES_MVC.Contexts
{
    public class FilmeDBContext : DbContext
    {
        public FilmeDBContext(DbContextOptions<FilmeDBContext> options) : base(options){}

        public DbSet<Filme> Filme{ get; set;}
        
    }
}