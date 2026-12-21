using System.ComponentModel.DataAnnotations;
using ServicePass.Web.Models;

namespace ServicePass.Web.ViewModels;

public class ServiceInput : ScheduleInput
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

    public decimal AlreadyPaid { get; private set; }

    public IEnumerable<ValidationResult> ValidateFor(decimal paid)
    {
        AlreadyPaid = paid;
        if (EndDate < StartDate)
            yield return new("Ngày cuối không được trước ngày bắt đầu.", [nameof(EndDate)]);
        if (TotalFee is not decimal fee || !IsValidMoney(fee) || fee < paid)
        {
            yield return new("Tổng phí phải là số nguyên dương, tối đa 18 chữ số và không thấp hơn số đã trả.", [nameof(TotalFee)]);
            yield break;
        }
        if (StartDate is DateOnly start && EndDate is DateOnly end && start <= end)
            foreach (var error in CheckSchedule(start, end, fee - paid)) yield return error;
    }

    public static ServiceInput From(ServicePeriod period) => new()
    {
        AlreadyPaid = period.Paid, Name = period.Name, Provider = period.Provider, Category = period.Category,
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
        ApplySchedule(period);
    }
}
