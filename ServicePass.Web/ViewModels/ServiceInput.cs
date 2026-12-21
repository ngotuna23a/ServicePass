using System.ComponentModel.DataAnnotations;
using ServicePass.Web.Models;

namespace ServicePass.Web.ViewModels;

public class ServiceInput : IValidatableObject
{
    [Required(ErrorMessage = "Hãy điền tên dịch vụ.")]
    [StringLength(100, ErrorMessage = "Tên dịch vụ tối đa 100 ký tự.")]
    public string Name { get; set; } = "";

    [StringLength(100, ErrorMessage = "Tên nhà cung cấp tối đa 100 ký tự.")]
    public string? Provider { get; set; }

    [StringLength(50, ErrorMessage = "Loại dịch vụ tối đa 50 ký tự.")]
    public string? Category { get; set; }

    [Required(ErrorMessage = "Hãy chọn ngày bắt đầu.")]
    public DateOnly? StartDate { get; set; }

    [Required(ErrorMessage = "Hãy chọn ngày cuối sử dụng.")]
    public DateOnly? EndDate { get; set; }

    [Required(ErrorMessage = "Hãy nhập tổng phí.")]
    public decimal? TotalFee { get; set; }

    public DateOnly? NextDueDate { get; set; }
    public decimal? NextPaymentAmount { get; set; }
    public string? Version { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (EndDate < StartDate)
            yield return new("Ngày cuối không được trước ngày bắt đầu.", [nameof(EndDate)]);
        if (TotalFee is decimal fee && !IsValidMoney(fee))
            yield return new("Tổng phí phải là số nguyên dương, tối đa 18 chữ số.", [nameof(TotalFee)]);
        if (NextPaymentAmount is decimal amount)
        {
            if (NextDueDate is null)
                yield return new("Cần chọn hạn trả khi nhập số tiền kỳ tới.", [nameof(NextDueDate)]);
            if (!IsValidMoney(amount) || amount > TotalFee)
                yield return new("Tiền kỳ tới phải là số nguyên dương và không vượt tổng phí.", [nameof(NextPaymentAmount)]);
        }
    }

    private static bool IsValidMoney(decimal amount) =>
        amount is > 0 and < 1_000_000_000_000_000_000m && decimal.IsInteger(amount);

    public static ServiceInput From(ServicePeriod period) => new()
    {
        Name = period.Name, Provider = period.Provider, Category = period.Category,
        StartDate = period.StartDate, EndDate = period.EndDate, TotalFee = period.TotalFee,
        NextDueDate = period.NextDueDate, NextPaymentAmount = period.NextPaymentAmount,
        Version = Convert.ToBase64String(period.Version)
    };

    public void ApplyTo(ServicePeriod period)
    {
        period.Name = Name.Trim();
        period.Provider = Provider?.Trim();
        period.Category = Category?.Trim();
        period.StartDate = StartDate!.Value;
        period.EndDate = EndDate!.Value;
        period.TotalFee = TotalFee!.Value;
        period.NextDueDate = NextDueDate;
        period.NextPaymentAmount = NextPaymentAmount;
    }
}
