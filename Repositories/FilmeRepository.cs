using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Filmes_MVC.Models;
using FILMES_MVC.Contexts;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace FILMES_MVC.Repositories
{
    public class FilmeRepository
    {
        private readonly FilmeDBContext _context;

        public FilmeRepository(FilmeDBContext context)
        {
            _context = context;
        }

        public List<Filme> ObterFilmes()
        {
            return _context.Filme.ToList();
        }
        
        public void Adicionar(Filme f)
        {
            _context.Filme.Add(f);
            _context.SaveChanges();
        
        }


    }
}