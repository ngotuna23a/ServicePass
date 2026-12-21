using System.ComponentModel.DataAnnotations;
using ServicePass.Web.Models;

namespace ServicePass.Web.ViewModels;

public abstract class ScheduleInput
{
    public DateOnly? NextDueDate { get; set; }
    public decimal? NextPaymentAmount { get; set; }
    public string? Version { get; set; }
    public string? Confirmation { get; set; }
    public string? Warning { get; private set; }
    public string? DateKey { get; private set; }

    protected static bool IsValidMoney(decimal amount) =>
        amount is > 0 and < 1_000_000_000_000_000_000m && decimal.IsInteger(amount);

    public IEnumerable<ValidationResult> CheckSchedule(DateOnly start, DateOnly end, decimal balance)
    {
        Warning = DateKey = null;
        if (balance == 0) yield break;
        if (NextPaymentAmount is decimal amount)
        {
            if (NextDueDate is null)
                yield return new("Cần chọn hạn trả khi nhập số tiền kỳ tới.", [nameof(NextDueDate)]);
            if (!IsValidMoney(amount) || amount > balance)
                yield return new("Tiền kỳ tới phải là số nguyên dương và không vượt số dư.", [nameof(NextPaymentAmount)]);
        }
        if (NextDueDate is not DateOnly due || (due >= start && due <= end)) yield break;
        DateKey = $"{start.DayNumber}-{end.DayNumber}-{due.DayNumber}";
        if (Confirmation == DateKey) yield break;
        Warning = due < start
            ? $"Hạn trả {due:dd/MM/yyyy} trước ngày bắt đầu {start:dd/MM/yyyy}."
            : $"Hạn trả {due:dd/MM/yyyy} sau ngày cuối sử dụng {end:dd/MM/yyyy}.";
        yield return new(Warning, [nameof(NextDueDate)]);
    }

    public void ApplySchedule(ServicePeriod period)
    {
        period.NextDueDate = period.Balance == 0 ? null : NextDueDate;
        period.NextPaymentAmount = period.Balance == 0 ? null : NextPaymentAmount;
    }
}
