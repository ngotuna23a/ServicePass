using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ServicePass.Web.Models;

public class ServicePeriod
{
    public int Id { get; set; }
    public List<Payment> Payments { get; } = [];
    public decimal Paid => Payments.Sum(p => p.Amount);
    public decimal Balance => TotalFee - Paid;
    public required string OwnerId { get; init; }
    [MaxLength(100)] public string Name { get; set; } = "";
    [MaxLength(100)] public string? Provider { get; set; }
    [MaxLength(50)] public string? Category { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    [Precision(18, 0)] public decimal TotalFee { get; set; }
    public DateOnly? NextDueDate { get; set; }
    [Precision(18, 0)] public decimal? NextPaymentAmount { get; set; }
    [Timestamp] public byte[] Version { get; set; } = [];
}
