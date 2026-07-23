using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SimKecamatan.Mvc.Models;
using SimKecamatan.Mvc.Services;

namespace SimKecamatan.Mvc.Controllers;

// Semua controller yang butuh login (selain Account) mewarisi dari kelas ini.
// Mengecek keberadaan SessionUser di setiap request; jika tidak ada -> redirect ke Login.
public abstract class BaseAuthController : Controller
{
    protected SessionUser? CurrentUser => HttpContext.Session.GetObject<SessionUser>("SessionUser");

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (CurrentUser is null)
        {
            context.Result = RedirectToAction("Login", "Account");
            return;
        }

        ViewBag.CurrentUser = CurrentUser;
        base.OnActionExecuting(context);
    }

    // Cek peran sederhana - dipakai manual di action yang butuh pembatasan role tertentu
    protected bool IsInRole(params string[] roles) =>
        CurrentUser is not null && roles.Contains(CurrentUser.Role, StringComparer.OrdinalIgnoreCase);
}
