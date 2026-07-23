using Microsoft.AspNetCore.Mvc;
using SimKecamatan.Mvc.Models;
using SimKecamatan.Mvc.Services;

namespace SimKecamatan.Mvc.Controllers;

// Meja kerja penandatanganan elektronik (TTE) - hanya diakses role Camat
public class CamatController : BaseAuthController
{
    private readonly IApiClientService _api;

    public CamatController(IApiClientService api)
    {
        _api = api;
    }

    public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context)
    {
        base.OnActionExecuting(context);
        if (context.Result is not null) return;

        if (!IsInRole("Camat"))
        {
            context.Result = RedirectToAction("AccessDenied", "Account");
        }
    }

    public async Task<IActionResult> Index()
    {
        var result = await _api.GetAsync<PagedResultViewModel<PengajuanSuratViewModel>>(
            "api/v1/pengajuan?halaman=1&perHalaman=50&status=" + Uri.EscapeDataString("Siap TTE Camat"));

        return View(result.Data?.Data ?? new List<PengajuanSuratViewModel>());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TandaTangani(Guid idPengajuan, string passphrase)
    {
        var result = await _api.PostAsync<object>("api/v1/camat/sign-document", new { IdPengajuan = idPengajuan, Passphrase = passphrase });

        TempData[result.Sukses ? "Sukses" : "Error"] = result.Sukses
            ? "Dokumen berhasil ditandatangani secara elektronik."
            : (result.PesanError ?? "Gagal melakukan tanda tangan elektronik.");

        return RedirectToAction(nameof(Index));
    }
}
