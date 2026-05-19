using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using APalavraEssential.Data;
using APalavraEssential.Models;
using Microsoft.EntityFrameworkCore;

namespace APalavraEssential.Pages;

public class CadastroModel : PageModel
{
    private readonly AppDbContext _context;

    public CadastroModel(AppDbContext context) => _context = context;

    [BindProperty]
    public string Nome { get; set; } = string.Empty;

    [BindProperty]
    public string Email { get; set; } = string.Empty;

    [BindProperty]
    public string Senha { get; set; } = string.Empty;

    public string? Erro { get; set; }
    public string? Sucesso { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Nome) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Senha))
        {
            Erro = "Todos os campos são obrigatórios.";
            return Page();
        }

        if (await _context.Usuarios.AnyAsync(u => u.Email == Email))
        {
            Erro = "E-mail já cadastrado.";
            return Page();
        }

        var usuario = new Usuario
        {
            Nome = Nome.Trim(),
            Email = Email.Trim(),
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(Senha),
            Role = "Usuario"   // sempre "Usuario" para novos cadastros
        };

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        Sucesso = "Conta criada com sucesso!";
        return Page();
    }
}
