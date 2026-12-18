
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using PortalShowcase.Data;
using PortalShowcase.Models;

namespace PortalShowcase.Controllers;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly PasswordHasher<Student> _passwordHasher;

    public AccountController(ApplicationDbContext context)
    {
        _context = context;
        _passwordHasher = new PasswordHasher<Student>();
    }

    // Afficher la page d'inscription
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    // Enregistrer un nouvel étudiant
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(
        string firstName,
        string lastName,
        string email,
        string password,
        string confirmPassword)
    {
        if (string.IsNullOrWhiteSpace(firstName) ||
            string.IsNullOrWhiteSpace(lastName) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            ViewBag.Error = "Tous les champs sont obligatoires.";
            return View();
        }

        if (password != confirmPassword)
        {
            ViewBag.Error = "Les mots de passe ne correspondent pas.";
            return View();
        }

        if (password.Length < 8)
        {
            ViewBag.Error = "Le mot de passe doit contenir au moins 8 caractères.";
            return View();
        }

        email = email.Trim().ToLowerInvariant();

        bool emailExists = await _context.Students
            .AnyAsync(s => s.Email.ToLower() == email);

        if (emailExists)
        {
            ViewBag.Error = "Cette adresse courriel existe déjà.";
            return View();
        }

        var student = new Student
        {
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            Email = email,
            Role = UserRole.Student,
            CreatedAt = DateTime.UtcNow
        };

        student.PasswordHash =
            _passwordHasher.HashPassword(student, password);

        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Votre compte a été créé avec succès.";

        return RedirectToAction(nameof(Login));
    }

    // Afficher la page de connexion
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    // Vérifier les identifiants et ouvrir une session
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            ViewBag.Error = "Veuillez remplir tous les champs.";
            return View();
        }

        email = email.Trim().ToLowerInvariant();

        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.Email.ToLower() == email);

        if (student == null)
        {
            ViewBag.Error = "Adresse courriel ou mot de passe incorrect.";
            return View();
        }

        var result = _passwordHasher.VerifyHashedPassword(
            student,
            student.PasswordHash,
            password
        );

        if (result == PasswordVerificationResult.Failed)
        {
            ViewBag.Error = "Adresse courriel ou mot de passe incorrect.";
            return View();
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, student.Id.ToString()),
            new Claim(ClaimTypes.Name, student.FirstName + " " + student.LastName),
            new Claim(ClaimTypes.Email, student.Email),
            new Claim(ClaimTypes.Role, student.Role.ToString())
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal
        );

        return RedirectToAction("Index", "Home");
    }

    // Déconnecter l'étudiant
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        return RedirectToAction(nameof(Login));
    }
}
