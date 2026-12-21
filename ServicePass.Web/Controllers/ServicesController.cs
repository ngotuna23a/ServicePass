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

    private IQueryable<ServicePeriod> Mine() => db.ServicePeriods.Include(p => p.Payments).Where(p => p.OwnerId == OwnerId);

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
        Check(input.ValidateFor(0));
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
        Check(input.ValidateFor(period.Paid));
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
    [HttpGet]
    public async Task<IActionResult> Pay(int id)
    {
        var period = await Mine().AsNoTracking().SingleOrDefaultAsync(p => p.Id == id);
        if (period == null) return NotFound();
        ViewBag.Period = period;
        return View(new PaymentInput
        {
            Version = Convert.ToBase64String(period.Version), RequestId = Guid.NewGuid(),
            PaidOn = Deadline.TodayInVietnam(clock), NextDueDate = period.NextDueDate
        });
    }

    [HttpPost]
    public async Task<IActionResult> Pay(int id, PaymentInput input)
    {
        var period = await Mine().SingleOrDefaultAsync(p => p.Id == id);
        if (period == null) return NotFound();
        var previous = period.Payments.SingleOrDefault(p => p.RequestId == input.RequestId);
        if (previous != null)
        {
            if (previous.Amount != input.Amount || previous.PaidOn != input.PaidOn)
                return Conflict("Mã ghi nhận đã được dùng cho khoản khác.");
            TempData["Notice"] = "Khoản này đã được ghi trước đó. Không ghi thêm.";
            return RedirectToAction(nameof(Index));
        }
        if (input.Version != Convert.ToBase64String(period.Version))
            return Conflict("Dữ liệu đã thay đổi. Hãy tải lại và kiểm tra số dư.");
        Check(input.ValidateFor(period, Deadline.TodayInVietnam(clock)));
        if (!ModelState.IsValid)
        {
            ViewBag.Period = period;
            return View(input);
        }
        input.ApplyTo(period);
        // Force a rowversion check even if the next deadline did not change.
        db.Entry(period).Property(p => p.TotalFee).IsModified = true;
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict("Số dư đã thay đổi. Hãy tải lại và kiểm tra lịch sử.");
        }
        catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 })
        {
            return Conflict("Khoản này đã được ghi. Hãy kiểm tra lịch sử.");
        }
        TempData["Notice"] = "Đã ghi nhận khoản thanh toán.";
        return RedirectToAction(nameof(Index));
    }

    private void Check(IEnumerable<System.ComponentModel.DataAnnotations.ValidationResult> errors)
    {
        foreach (var error in errors)
            ModelState.AddModelError(error.MemberNames.FirstOrDefault() ?? "", error.ErrorMessage!);
    }
}
