using Microsoft.AspNetCore.Mvc;
using SimKecamatan.Mvc.Models;
using SimKecamatan.Mvc.Services;

namespace SimKecamatan.Mvc.Controllers;

public class AccountController : Controller
{
    private readonly IApiClientService _api;

    public AccountController(IApiClientService api)
    {
        _api = api;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (HttpContext.Session.GetObject<SessionUser>("SessionUser") is not null)
            return RedirectToAction("Index", "Home");

        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _api.PostAsync<LoginResponseDto>("api/v1/auth/login", new { model.Username, model.Password });

        if (!result.Sukses || result.Data is null)
        {
            model.ErrorMessage = result.PesanError ?? "Username atau password salah.";
            return View(model);
        }

        HttpContext.Session.SetObject("SessionUser", new SessionUser
        {
            Token = result.Data.Token,
            Username = result.Data.Username,
            Role = result.Data.Role,
            ExpiredAt = result.Data.ExpiredAt
        });

        return RedirectToAction("Index", "Home");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }

    public IActionResult AccessDenied() => View();
}

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime ExpiredAt { get; set; }
}
