using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;

namespace AivexPlus.Web.Areas.Admin;

/// <summary>Base for dashboard views: L("English", "عربي") picks the dashboard's own language.</summary>
public abstract class AdminPage<TModel> : RazorPage<TModel>
{
    public bool Ar => AdminLang.IsArabic(Context.Request);
    public string L(string en, string ar) => Ar ? ar : en;
}

[Area("Admin"), Authorize]
public abstract class AdminController : Controller
{
    protected string L(string en, string ar) => AdminLang.IsArabic(Request) ? ar : en;
    protected void Toast(string en, string ar, bool error = false)
    {
        TempData["Toast"] = L(en, ar);
        TempData["ToastError"] = error;
    }
}

static class AdminLang
{
    public const string Cookie = "aivex-admin-lang";
    public static bool IsArabic(HttpRequest r) => r.Cookies[Cookie] == "ar";
}
