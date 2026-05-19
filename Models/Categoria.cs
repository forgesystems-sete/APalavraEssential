using System.ComponentModel.DataAnnotations;

namespace APalavraEssential.Models;

public class Categoria
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome da categoria é obrigatório.")]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;
}
