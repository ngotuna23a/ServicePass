using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServicePass.Web.Data;
using ServicePass.Web.Models;
using ServicePass.Web.Services;
using ServicePass.Web.ViewModels;

namespace ServicePass.Web.Controllers;

public class ServicesController(AppDbContext db, TimeProvider clock) : Controller
{
    private string OwnerId => User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new InvalidOperationException("Thiếu mã tài khoản.");

    private IQueryable<ServicePeriod> Mine() => db.ServicePeriods.Where(p => p.OwnerId == OwnerId);

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewBag.Today = Deadline.TodayInVietnam(clock);
        return View(await Mine().AsNoTracking().OrderBy(p => p.EndDate).ThenBy(p => p.Id).ToListAsync());
    }

    [HttpGet]
    public IActionResult Create() =>
        View("Form", new ServiceInput { StartDate = Deadline.TodayInVietnam(clock) });

    [HttpPost]
    public async Task<IActionResult> Create(ServiceInput input)
    {
        if (!ModelState.IsValid) return View("Form", input);
        var period = new ServicePeriod { OwnerId = OwnerId };
        input.ApplyTo(period);
        db.ServicePeriods.Add(period);
        await db.SaveChangesAsync();
        TempData["Notice"] = "Đã thêm dịch vụ.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var period = await Mine().AsNoTracking().SingleOrDefaultAsync(p => p.Id == id);
        return period == null ? NotFound() : View("Form", ServiceInput.From(period));
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, ServiceInput input)
    {
        var period = await Mine().SingleOrDefaultAsync(p => p.Id == id);
        if (period == null) return NotFound();
        if (!ModelState.IsValid) return View("Form", input);
        if (input.Version != Convert.ToBase64String(period.Version))
            return Conflict("Dữ liệu đã thay đổi. Hãy tải lại trang trước khi sửa.");

        input.ApplyTo(period);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict("Dữ liệu đã thay đổi. Hãy tải lại trang trước khi sửa.");
        }
        TempData["Notice"] = "Đã cập nhật dịch vụ.";
        return RedirectToAction(nameof(Index));
    }
}
