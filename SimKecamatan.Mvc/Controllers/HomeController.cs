using Microsoft.AspNetCore.Mvc;
using SimKecamatan.Mvc.Models;
using SimKecamatan.Mvc.Services;

namespace SimKecamatan.Mvc.Controllers;

public class HomeController : BaseAuthController
{
    private readonly IApiClientService _api;

    public HomeController(IApiClientService api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _api.GetAsync<DashboardViewModel>("api/v1/dashboard/ringkasan");
        var model = result.Sukses && result.Data is not null ? result.Data : new DashboardViewModel();
        return View(model);
    }

    public IActionResult Error() => View();
}
