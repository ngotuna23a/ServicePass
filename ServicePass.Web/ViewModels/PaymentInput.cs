using System.ComponentModel.DataAnnotations;
using ServicePass.Web.Models;

namespace ServicePass.Web.ViewModels;

public class PaymentInput : ScheduleInput
{
    public Guid RequestId { get; set; }
    [Required(ErrorMessage = "Hãy chọn ngày đã trả.")]
    public DateOnly? PaidOn { get; set; }
    [Required(ErrorMessage = "Hãy nhập số tiền đã trả.")]
    public decimal? Amount { get; set; }

    public IEnumerable<ValidationResult> ValidateFor(ServicePeriod period, DateOnly today)
    {
        if (RequestId == Guid.Empty) yield return new("Vui lòng tải lại trang.");
        if (PaidOn is null || PaidOn > today)
            yield return new("Ngày đã trả phải từ hôm nay trở về trước.");
        if (Amount is not decimal amount || !IsValidMoney(amount) || amount > period.Balance)
        {
            yield return new("Khoản trả phải là số nguyên dương và không vượt số dư.");
            yield break;
        }
        foreach (var error in CheckSchedule(period.StartDate, period.EndDate, period.Balance - amount))
            yield return error;
    }

    public void ApplyTo(ServicePeriod period)
    {
        period.Payments.Add(new Payment { RequestId = RequestId, PaidOn = PaidOn!.Value, Amount = Amount!.Value });
        ApplySchedule(period);
    }
}
