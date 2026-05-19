using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using APalavraEssential.Data;
using APalavraEssential.Models;

namespace APalavraEssential.Pages.Palavra;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context) => _context = context;

    public ILookup<string, Models.Palavra> Agrupado { get; set; }
        = Enumerable.Empty<Models.Palavra>().ToLookup(_ => string.Empty);

    public async Task OnGetAsync()
    {
        var palavras = await _context.Palavras
            .Include(p => p.Categoria)
            .OrderBy(p => p.CategoriaId)
            .ThenByDescending(p => p.DataCriacao)
            .ToListAsync();

        Agrupado = palavras.ToLookup(p => p.Categoria?.Nome ?? "Sem Categoria");
    }
}
