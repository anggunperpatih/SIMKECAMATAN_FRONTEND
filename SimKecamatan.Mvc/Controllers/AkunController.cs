using Microsoft.AspNetCore.Mvc;
using SimKecamatan.Mvc.Models;
using SimKecamatan.Mvc.Services;

namespace SimKecamatan.Mvc.Controllers;

// Hanya Admin yang boleh mengelola akun login (requirement eksplisit)
public class AkunController : BaseAuthController
{
    private readonly IApiClientService _api;

    public AkunController(IApiClientService api)
    {
        _api = api;
    }

    public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context)
    {
        base.OnActionExecuting(context);
        if (context.Result is not null) return; // sudah redirect ke Login

        if (!IsInRole("Admin"))
        {
            context.Result = RedirectToAction("AccessDenied", "Account");
        }
    }

    public async Task<IActionResult> Index()
    {
        var result = await _api.GetAsync<List<AkunViewModel>>("api/v1/akun");
        return View(result.Data ?? new List<AkunViewModel>());
    }

    public IActionResult Create() => View(new CreateAkunViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateAkunViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _api.PostAsync<object>("api/v1/akun", model);
        if (!result.Sukses)
        {
            ModelState.AddModelError("", result.PesanError ?? "Gagal membuat akun login.");
            return View(model);
        }

        TempData["Sukses"] = "Akun login berhasil dibuat.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UbahStatus(int id, string role, bool statusAktif)
    {
        var result = await _api.PutAsync($"api/v1/akun/{id}", new { Role = role, StatusAktif = statusAktif });
        TempData[result.Sukses ? "Sukses" : "Error"] = result.Sukses ? "Akun berhasil diperbarui." : (result.PesanError ?? "Gagal memperbarui akun.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(int id, string passwordBaru)
    {
        var result = await _api.PutAsync($"api/v1/akun/{id}/reset-password", new { PasswordBaru = passwordBaru });
        TempData[result.Sukses ? "Sukses" : "Error"] = result.Sukses ? "Password berhasil direset." : (result.PesanError ?? "Gagal reset password.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _api.DeleteAsync($"api/v1/akun/{id}");
        TempData["Sukses"] = "Akun berhasil dihapus.";
        return RedirectToAction(nameof(Index));
    }
}
