using Microsoft.EntityFrameworkCore;

namespace ServicePass.Web.Models;

public class Payment
{
    public int Id { get; set; }
    public int ServicePeriodId { get; set; }
    public Guid RequestId { get; set; }
    public DateOnly PaidOn { get; set; }
    [Precision(18, 0)] public decimal Amount { get; set; }
}
