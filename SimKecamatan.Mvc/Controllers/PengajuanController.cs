using Microsoft.AspNetCore.Mvc;
using SimKecamatan.Mvc.Models;
using SimKecamatan.Mvc.Services;

namespace SimKecamatan.Mvc.Controllers;

public class PengajuanController : BaseAuthController
{
    private readonly IApiClientService _api;

    public PengajuanController(IApiClientService api)
    {
        _api = api;
    }

    // Grid + pagination 10/halaman + filter pencarian & status
    public async Task<IActionResult> Index(int halaman = 1, string? keyword = null, string? status = null)
    {
        var query = $"api/v1/pengajuan?halaman={halaman}&perHalaman=10&keyword={Uri.EscapeDataString(keyword ?? "")}&status={Uri.EscapeDataString(status ?? "")}";
        var result = await _api.GetAsync<PagedResultViewModel<PengajuanSuratViewModel>>(query);

        ViewBag.Keyword = keyword;
        ViewBag.Status = status;
        ViewBag.DaftarStatus = new[] { "Antrean", "Diproses", "Siap TTE Camat", "Selesai", "Ditolak" };
        return View(result.Data ?? new PagedResultViewModel<PengajuanSuratViewModel>());
    }

    public async Task<IActionResult> Create()
    {
        var jenisResult = await _api.GetAsync<List<JenisSuratViewModel>>("api/v1/jenissurat");
        var model = new CreatePengajuanViewModel { DaftarJenisSurat = jenisResult.Data ?? new() };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreatePengajuanViewModel model)
    {
        var result = await _api.PostAsync<object>("api/v1/pengajuan", new
        {
            model.NIK,
            model.IDJenisSurat,
            model.Keterangan
        });

        if (!result.Sukses)
        {
            var jenisResult = await _api.GetAsync<List<JenisSuratViewModel>>("api/v1/jenissurat");
            model.DaftarJenisSurat = jenisResult.Data ?? new();
            ModelState.AddModelError("", result.PesanError ?? "Gagal membuat pengajuan surat.");
            return View(model);
        }

        TempData["Sukses"] = "Pengajuan surat berhasil dibuat.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Detail(Guid id)
    {
        var result = await _api.GetAsync<PengajuanSuratViewModel>($"api/v1/pengajuan/{id}");
        if (!result.Sukses || result.Data is null) return NotFound();
        return View(result.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UbahStatus(Guid id, string statusBerkas, string? keterangan)
    {
        var result = await _api.PutAsync($"api/v1/pengajuan/{id}/status", new { StatusBerkas = statusBerkas, Keterangan = keterangan });
        TempData[result.Sukses ? "Sukses" : "Error"] = result.Sukses
            ? "Status berkas berhasil diperbarui."
            : (result.PesanError ?? "Gagal memperbarui status.");
        return RedirectToAction(nameof(Detail), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        if (!IsInRole("Admin"))
        {
            TempData["Error"] = "Hanya Admin yang dapat menghapus pengajuan.";
            return RedirectToAction(nameof(Index));
        }

        await _api.DeleteAsync($"api/v1/pengajuan/{id}");
        TempData["Sukses"] = "Pengajuan berhasil dihapus.";
        return RedirectToAction(nameof(Index));
    }
}
