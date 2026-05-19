using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using APalavraEssential.Data;
using Microsoft.EntityFrameworkCore;

namespace APalavraEssential.Pages;

public class LoginModel : PageModel
{
    private readonly AppDbContext _context;

    public LoginModel(AppDbContext context) => _context = context;

    [BindProperty]
    public string Email { get; set; } = string.Empty;

    [BindProperty]
    public string Senha { get; set; } = string.Empty;

    public string? Erro { get; set; }

    public IActionResult OnGet()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToPage("/Index");
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == Email);

        if (usuario == null || !BCrypt.Net.BCrypt.Verify(Senha, usuario.SenhaHash))
        {
            Erro = "E-mail ou senha inválidos.";
            return Page();
        }

        // Usa a role que está no banco (padrão "Usuario" para cadastros normais)
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, usuario.Nome),
            new(ClaimTypes.Email, usuario.Email),
            new(ClaimTypes.Role, usuario.Role)   // "Admin" só para o admin do seeder
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = false });

        // Redireciona Admin para o painel, usuários comuns para home
        if (usuario.Role == "Admin")
            return RedirectToPage("/Admin/Index");
        return RedirectToPage("/Index");
    }
}
