
using FILMES_MVC.Models;
using FILMES_MVC.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FILMES_MVC.Controllers
{
    [Route("[controller]")]
    public class FilmeController : Controller
    {
        private readonly FilmeRepository _repository;

        public FilmeController(FilmeRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            List<Filme> filmes = _repository.ObterFilmes();
            return View(filmes);
        }

    }
}