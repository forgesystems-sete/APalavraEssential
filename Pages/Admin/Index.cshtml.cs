using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using APalavraEssential.Data;
using APalavraEssential.Models;

namespace APalavraEssential.Pages.Admin;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context) => _context = context;

    [BindProperty]
    public string Titulo { get; set; } = string.Empty;

    [BindProperty]
    public string Conteudo { get; set; } = string.Empty;

    [BindProperty]
    public int CategoriaId { get; set; }

    public List<Categoria> Categorias { get; set; } = new();

    public async Task OnGetAsync()
    {
        Categorias = await _context.Categorias.OrderBy(c => c.Nome).ToListAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Usa o nome completo para evitar conflito com o namespace Palavra
        var palavra = new APalavraEssential.Models.Palavra
        {
            Titulo = Titulo,
            Conteudo = Conteudo,
            CategoriaId = CategoriaId,
            DataCriacao = DateTime.UtcNow
        };

        var validacao = new System.ComponentModel.DataAnnotations.ValidationContext(palavra);
        var erros = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
        bool valido = System.ComponentModel.DataAnnotations.Validator.TryValidateObject(palavra, validacao, erros, true);

        if (!valido)
        {
            foreach (var e in erros)
                ModelState.AddModelError(string.Empty, e.ErrorMessage ?? "Erro de validação.");
            Categorias = await _context.Categorias.OrderBy(c => c.Nome).ToListAsync();
            return Page();
        }

        _context.Palavras.Add(palavra);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Palavra salva com sucesso!";
        return RedirectToPage("/Palavra/Index");
    }
}
