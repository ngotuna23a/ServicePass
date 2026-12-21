using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ServicePass.Web.ViewModels;

namespace ServicePass.Web.Controllers;

public class AccountController(UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn)
    : Controller
{
    [AllowAnonymous, HttpGet]
    public IActionResult Login() => View("Access", new AccountInput());

    [AllowAnonymous, HttpGet]
    public IActionResult Register() => View("Access", new AccountInput());

    [AllowAnonymous, HttpPost]
    public async Task<IActionResult> Register(AccountInput input)
    {
        if (!ModelState.IsValid) return View("Access", input);
        var email = input.Email.Trim();
        var account = new IdentityUser { UserName = email, Email = email };
        var result = await users.CreateAsync(account, input.Password);
        if (!result.Succeeded)
        {
            ModelState.AddModelError("", "Chưa tạo được tài khoản. Hãy kiểm tra email và yêu cầu mật khẩu.");
            return View("Access", input);
        }
        await signIn.SignInAsync(account, isPersistent: false);
        return RedirectToAction("Index", "Services");
    }

    [AllowAnonymous, HttpPost]
    public async Task<IActionResult> Login(AccountInput input)
    {
        if (!ModelState.IsValid) return View("Access", input);
        var result = await signIn.PasswordSignInAsync(input.Email.Trim(), input.Password,
            isPersistent: false, lockoutOnFailure: true);
        if (result.Succeeded) return RedirectToAction("Index", "Services");
        ModelState.AddModelError("", "Đăng nhập chưa thành công. Kiểm tra thông tin hoặc thử lại sau.");
        return View("Access", input);
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }
}
