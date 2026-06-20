using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartAdmin.Data;
using SmartAdmin.Domain.Entities;
using SmartAdmin.Domain.Enums;

namespace SmartAdmin.Controllers.Admin;

[Authorize(Roles = "Admin")]
[Route("admin/users")]
public class AdminUsersController(UserManager<ApplicationUser> userManager, AppDbContext db) : Controller
{
    [Route("")]
    public async Task<IActionResult> Index(string? role, string? q)
    {
        var users = userManager.Users.Include(u => u.ClientProfile).Include(u => u.EmployeeProfile);
        var list = await (string.IsNullOrEmpty(q)
            ? users.ToListAsync()
            : users.Where(u => u.Email!.Contains(q) || u.FirstName.Contains(q) || u.LastName.Contains(q)).ToListAsync());

        if (!string.IsNullOrEmpty(role))
        {
            var usersInRole = await userManager.GetUsersInRoleAsync(role);
            list = list.Where(u => usersInRole.Any(r => r.Id == u.Id)).ToList();
        }

        ViewBag.Role = role;
        ViewBag.Query = q;
        return View(list);
    }

    [Route("{id}")]
    public async Task<IActionResult> Details(string id)
    {
        var user = await userManager.Users
            .Include(u => u.ClientProfile).ThenInclude(c => c!.Requests).ThenInclude(r => r.Service)
            .Include(u => u.EmployeeProfile)
            .FirstOrDefaultAsync(u => u.Id == id);
        if (user == null) return NotFound();
        ViewBag.Roles = await userManager.GetRolesAsync(user);
        return View(user);
    }

    [HttpPost, Route("{id}/toggle"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null) return NotFound();
        user.IsActive = !user.IsActive;
        await userManager.UpdateAsync(user);
        return Json(new { success = true, isActive = user.IsActive });
    }

    [HttpGet, Route("create-employee")]
    public IActionResult CreateEmployee() => View();

    [HttpPost, Route("create-employee"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateEmployee(string firstName, string lastName, string email, string phone, string position, string password)
    {
        var user = new ApplicationUser
        {
            UserName = email, Email = email,
            FirstName = firstName, LastName = lastName,
            PhoneNumber = phone, EmailConfirmed = true
        };
        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, Roles.Employee);
            db.Employees.Add(new Employee { UserId = user.Id, Position = position });
            await db.SaveChangesAsync();
            TempData["Success"] = "تم إنشاء حساب الموظف بنجاح";
            return RedirectToAction("Index");
        }
        foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
        return View();
    }
}
