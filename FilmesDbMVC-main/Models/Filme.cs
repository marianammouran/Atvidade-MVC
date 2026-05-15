using System.ComponentModel.DataAnnotations;

namespace FILMES_MVC.Models
{
    public class Filme
    {
        public int Id {get; set;}

        [Required]
        public string Titulo { get; set; }

        public string Sinopse { get; set; }

        [Required]
        public int Ano { get; set; }

        [Required]
        [Range(0, 10)]
        public decimal Nota { get; set; }

        public string Comentario { get; set; }
    }
}