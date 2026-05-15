using Filmes_MVC.Models;
using FILMES_MVC.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FILMES_MVC.Controllers
{
    public class FilmeController : Controller
    {
        private readonly FilmeRepository _repository;

        public FilmeController(FilmeRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult Index()
        {
            @ViewData["Title"] = "Lista";
            List<Filme> filmes = _repository.ObterFilmes();
            ViewBag.TotalFilmes = filmes.Count;
            return View(filmes);
        }

        [HttpGet]
        public IActionResult Cadastro()
        {
            ViewData["Title"] = "Cadastro";
            return View();
        }

        [HttpPost]
        public IActionResult Cadastro(Filme f)
        {
            string notaString = Request.Form["nota"].ToString().Replace(".", ",");

            if (decimal.TryParse(notaString, out var notaConvertida))
            {
                f.Nota = notaConvertida;
            }

            _repository.Adicionar(f);
            return RedirectToAction("Index");
        }
    }
}