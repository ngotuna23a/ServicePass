using ServicePass.Web.Models;
using ServicePass.Web.Services;
using ServicePass.Web.ViewModels;

namespace ServicePass.Tests.Unit;

public class PaymentTests
{
    private static readonly DateOnly Today = new(2026, 12, 21);
    private static ServicePeriod Period() => new()
    {
        OwnerId = "demo", StartDate = Today, EndDate = Today.AddDays(10), TotalFee = 1000000,
        NextDueDate = Today.AddDays(3), NextPaymentAmount = 400000
    };

    [Theory]
    [InlineData(-4, "Quá hạn 4 ngày")]
    [InlineData(-1, "Quá hạn 1 ngày")]
    [InlineData(0, "Đến hạn hôm nay")]
    [InlineData(1, "Sắp đến hạn · còn 1 ngày")]
    [InlineData(7, "Sắp đến hạn · còn 7 ngày")]
    [InlineData(8, "Chưa đến hạn")]
    public void PaymentUsesIndependentDate(int offset, string label) =>
        Assert.Equal(label, Deadline.Payment(Today.AddDays(offset), Today, 100).Text);

    [Fact]
    public void MissingDueAndSettledAreDifferent()
    {
        Assert.Equal("Chưa xác định hạn", Deadline.Payment(null, Today, 10).Text);
        Assert.Equal("Đã thanh toán đủ", Deadline.Payment(Today.AddDays(-4), Today, 0).Text);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(11)]
    public void ConfirmationAppliesOnlyToExactDates(int offset)
    {
        var input = ServiceInput.From(Period());
        input.NextDueDate = Today.AddDays(offset);
        Assert.Single(input.ValidateFor(0));
        Assert.NotNull(input.Warning);
        input.Confirmation = input.DateKey;
        Assert.Empty(input.ValidateFor(0));
        input.NextDueDate = Today.AddDays(offset * 2);
        Assert.Single(input.ValidateFor(0));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(10)]
    public void BoundaryDoesNotNeedConfirmation(int offset)
    {
        var input = ServiceInput.From(Period());
        input.NextDueDate = Today.AddDays(offset);
        Assert.Empty(input.ValidateFor(0));
    }

    private static PaymentInput Pay(decimal amount) => new()
    {
        RequestId = Guid.NewGuid(), Amount = amount, PaidOn = Today, NextDueDate = Today.AddDays(3)
    };

    [Fact]
    public void PartialThenFullPaymentClearsScheduleWithoutAffectingUsage()
    {
        var p = Period();
        var first = Pay(300000);
        Assert.Empty(first.ValidateFor(p, Today));
        first.ApplyTo(p);
        Assert.Equal(700000, p.Balance);
        Assert.Null(p.NextPaymentAmount);
        Assert.Equal(Today.AddDays(3), p.NextDueDate);
        var last = Pay(700000);
        Assert.Empty(last.ValidateFor(p, Today));
        last.ApplyTo(p);
        Assert.Equal(0, p.Balance);
        Assert.Null(p.NextDueDate);
        Assert.Null(p.NextPaymentAmount);
        Assert.Equal(Today.AddDays(10), p.EndDate);
        Assert.Equal(2, p.Payments.Count);
    }

    [Fact]
    public void NewScheduleAndFeeRespectRecordedPayments()
    {
        var p = Period();
        Pay(600000).ApplyTo(p);
        var next = Pay(100000);
        next.NextPaymentAmount = 300001;
        Assert.NotEmpty(next.ValidateFor(p, Today));
        var edit = ServiceInput.From(p);
        edit.TotalFee = 599999;
        Assert.NotEmpty(edit.ValidateFor(p.Paid));
        edit.TotalFee = p.Paid;
        Assert.Empty(edit.ValidateFor(p.Paid));
        edit.ApplyTo(p);
        Assert.Null(p.NextDueDate);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(0.5)]
    [InlineData(400001)]
    public void InvalidPaymentLeavesBalanceUntouched(double amount)
    {
        var p = Period();
        Pay(600000).ApplyTo(p);
        Assert.NotEmpty(Pay((decimal)amount).ValidateFor(p, Today));
        Assert.Equal(400000, p.Balance);
    }

    [Fact]
    public void ActualPaymentCannotBeInFuture()
    {
        var input = Pay(500);
        input.PaidOn = Today.AddDays(1);
        Assert.NotEmpty(input.ValidateFor(Period(), Today));
    }
}
