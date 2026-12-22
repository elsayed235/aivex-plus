using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AivexPlus.Web.Areas.Admin.Controllers;

public class AuthController(SignInManager<IdentityUser> signIn) : AdminController
{
    [HttpGet("/admin/login"), AllowAnonymous]
    public IActionResult Login(string? returnUrl) =>
        User.Identity!.IsAuthenticated ? Redirect("/admin") : View(model: returnUrl);

    [HttpPost("/admin/login"), AllowAnonymous]
    public async Task<IActionResult> Login(string? email, string? password, string? returnUrl)
    {
        var result = await signIn.PasswordSignInAsync(email?.Trim() ?? "", password ?? "", isPersistent: true, lockoutOnFailure: true);
        if (result.Succeeded) return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl : "/admin");
        ViewData["Error"] = result.IsLockedOut
            ? L("Too many wrong attempts. Try again in 10 minutes.", "محاولات خاطئة كثيرة. حاول بعد 10 دقائق.")
            : L("Wrong email or password.", "البريد أو كلمة المرور غير صحيحة.");
        ViewData["Email"] = email;
        return View(model: returnUrl);
    }

    [HttpPost("/admin/logout")]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return Redirect("/admin/login");
    }

    [HttpPost("/admin/lang"), AllowAnonymous]
    public IActionResult Lang(string to, string? back)
    {
        Response.Cookies.Append(AdminLang.Cookie, to == "ar" ? "ar" : "en", new() { MaxAge = TimeSpan.FromDays(365), HttpOnly = true, SameSite = SameSiteMode.Lax, IsEssential = true });
        return LocalRedirect(Url.IsLocalUrl(back) ? back : "/admin");
    }
}

public class UsersController(UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn) : AdminController
{
    [HttpGet("/admin/users")]
    public async Task<IActionResult> Index() => View(await users.Users.OrderBy(u => u.Email).ToListAsync());

    [HttpPost("/admin/users/add")]
    public async Task<IActionResult> Add([EmailAddress] string? email, string? password)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(email))
            Toast("Enter a valid email.", "اكتب بريدًا إلكترونيًا صحيحًا.", error: true);
        else
        {
            email = email.Trim();
            Report(await users.CreateAsync(new IdentityUser { UserName = email, Email = email, EmailConfirmed = true, LockoutEnabled = true }, password ?? ""),
                "Admin added.", "تمت إضافة المسؤول.");
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/admin/users/password")]
    public async Task<IActionResult> Password(string? current, string? next)
    {
        var me = (await users.GetUserAsync(User))!;
        var result = await users.ChangePasswordAsync(me, current ?? "", next ?? "");
        if (result.Succeeded) await signIn.RefreshSignInAsync(me);
        Report(result, "Password changed. Other devices are signed out.", "تم تغيير كلمة المرور. وسيُسجّل الخروج من الأجهزة الأخرى.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/admin/users/delete/{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await users.FindByIdAsync(id);
        if (user is null) return NotFound();
        if (user.Id == users.GetUserId(User)) Toast("You cannot delete your own account.", "لا يمكنك حذف حسابك.", error: true);
        else Report(await users.DeleteAsync(user), "Admin deleted.", "تم حذف المسؤول.");
        return RedirectToAction(nameof(Index));
    }

    void Report(IdentityResult result, string en, string ar)
    {
        if (result.Succeeded) { Toast(en, ar); return; }
        var e = result.Errors.First();
        var arabic = e.Code switch
        {
            "PasswordMismatch" => "كلمة المرور الحالية غير صحيحة.",
            "PasswordTooShort" => "كلمة المرور يجب ألا تقل عن 10 أحرف.",
            "PasswordRequiresDigit" => "كلمة المرور تحتاج إلى رقم واحد على الأقل.",
            "PasswordRequiresLower" => "كلمة المرور تحتاج إلى حرف إنجليزي صغير على الأقل.",
            "DuplicateEmail" or "DuplicateUserName" => "هذا البريد مسجّل بالفعل.",
            _ => e.Description,
        };
        Toast(e.Description, arabic, error: true);
    }
}
