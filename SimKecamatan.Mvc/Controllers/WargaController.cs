using Microsoft.AspNetCore.Mvc;
using SimKecamatan.Mvc.Models;
using SimKecamatan.Mvc.Services;

namespace SimKecamatan.Mvc.Controllers;

public class WargaController : BaseAuthController
{
    private readonly IApiClientService _api;

    public WargaController(IApiClientService api)
    {
        _api = api;
    }

    // Grid + pagination 10/halaman + filter pencarian
    public async Task<IActionResult> Index(int halaman = 1, string? keyword = null)
    {
        var query = $"api/v1/warga?halaman={halaman}&perHalaman=10&keyword={Uri.EscapeDataString(keyword ?? "")}";
        var result = await _api.GetAsync<PagedResultViewModel<WargaViewModel>>(query);

        ViewBag.Keyword = keyword;
        return View(result.Data ?? new PagedResultViewModel<WargaViewModel>());
    }

    public IActionResult Create() => View(new WargaViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(WargaViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _api.PostAsync<WargaViewModel>("api/v1/warga", model);
        if (!result.Sukses)
        {
            ModelState.AddModelError("", result.PesanError ?? "Gagal menyimpan data warga.");
            return View(model);
        }

        TempData["Sukses"] = "Data warga berhasil ditambahkan.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(string nik)
    {
        var result = await _api.GetAsync<WargaViewModel>($"api/v1/warga/{nik}");
        if (!result.Sukses || result.Data is null) return NotFound();
        return View(result.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string nik, WargaViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _api.PutAsync($"api/v1/warga/{nik}", model);
        if (!result.Sukses)
        {
            ModelState.AddModelError("", result.PesanError ?? "Gagal memperbarui data warga.");
            return View(model);
        }

        TempData["Sukses"] = "Data warga berhasil diperbarui.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string nik)
    {
        if (!IsInRole("Admin", "Operator"))
        {
            TempData["Error"] = "Anda tidak memiliki izin menghapus data warga.";
            return RedirectToAction(nameof(Index));
        }

        await _api.DeleteAsync($"api/v1/warga/{nik}");
        TempData["Sukses"] = "Data warga berhasil dihapus.";
        return RedirectToAction(nameof(Index));
    }
}
