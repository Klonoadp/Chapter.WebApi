using System.ComponentModel.DataAnnotations;

namespace Chapter.WebApi.Models
{
    public class Livro
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O título é obrigatório.")]
        [MinLength(1, ErrorMessage = "O título deve ser informado.")]
        public string Titulo { get; set; } = string.Empty;

        [Range(1, int.MaxValue,
            ErrorMessage = "A quantidade de páginas deve ser maior que zero.")]
        public int QuantidadePaginas { get; set; }

        public bool Disponivel { get; set; }
    }
}