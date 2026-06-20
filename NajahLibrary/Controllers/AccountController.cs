using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SmartAdmin.Domain.Entities;
using SmartAdmin.Domain.Enums;
using SmartAdmin.Repositories.Interfaces;
using SmartAdmin.ViewModels;

namespace SmartAdmin.Controllers;

public class AccountController(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IUnitOfWork uow) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = await userManager.FindByEmailAsync(vm.Email);
        if (user == null || !user.IsActive)
        {
            ModelState.AddModelError("", "البريد الإلكتروني أو كلمة المرور غير صحيحة");
            return View(vm);
        }

        var result = await signInManager.PasswordSignInAsync(user, vm.Password, vm.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded)
        {
            user.LastLoginAt = DateTime.UtcNow;
            await userManager.UpdateAsync(user);

            if (await userManager.IsInRoleAsync(user, Roles.Admin))
                return RedirectToAction("Index", "AdminDashboard");

            return LocalRedirect(vm.ReturnUrl ?? "/");
        }

        if (result.IsLockedOut)
            ModelState.AddModelError("", "تم تعطيل الحساب مؤقتاً. حاول مرة أخرى بعد 5 دقائق");
        else
            ModelState.AddModelError("", "البريد الإلكتروني أو كلمة المرور غير صحيحة");

        return View(vm);
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        return View(new RegisterViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = new ApplicationUser
        {
            UserName = vm.Email,
            Email = vm.Email,
            FirstName = vm.FirstName,
            LastName = vm.LastName,
            PhoneNumber = vm.PhoneNumber,
            City = vm.City,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, vm.Password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, Roles.Client);
            await uow.Clients.AddAsync(new Client { UserId = user.Id });
            await uow.SaveChangesAsync();

            await signInManager.SignInAsync(user, isPersistent: false);
            TempData["Success"] = "تم إنشاء حسابك بنجاح! مرحباً بك في Najah Library";
            return RedirectToAction("Index", "Home");
        }

        foreach (var error in result.Errors)
            ModelState.AddModelError("", error.Description);

        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var client = await uow.Clients.FirstOrDefaultAsync(c => c.UserId == user.Id);
        var totalRequests = client != null
            ? await uow.ServiceRequests.CountAsync(r => r.ClientId == client.Id)
            : 0;
        var completedRequests = client != null
            ? await uow.ServiceRequests.CountAsync(r => r.ClientId == client.Id && r.Status == Domain.Enums.RequestStatus.Completed)
            : 0;

        var vm = new ProfileViewModel
        {
            UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email ?? "",
            PhoneNumber = user.PhoneNumber,
            CIN = user.CIN,
            Address = user.Address,
            City = user.City,
            AvatarUrl = user.AvatarUrl,
            TotalRequests = totalRequests,
            CompletedRequests = completedRequests
        };
        return View(vm);
    }

    [HttpGet("/account/access-denied")]
    public IActionResult AccessDenied()
    {
        TempData["Warning"] = "ليس لديك صلاحية للوصول إلى هذه الصفحة";
        return View();
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = await userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        user.FirstName = vm.FirstName;
        user.LastName = vm.LastName;
        user.PhoneNumber = vm.PhoneNumber;
        user.CIN = vm.CIN;
        user.Address = vm.Address;
        user.City = vm.City;

        await userManager.UpdateAsync(user);
        TempData["Success"] = "تم تحديث ملفك الشخصي بنجاح";
        return RedirectToAction("Profile");
    }
}
