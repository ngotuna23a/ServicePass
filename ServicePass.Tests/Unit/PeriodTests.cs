using System.ComponentModel.DataAnnotations;
using ServicePass.Web.Services;
using ServicePass.Web.ViewModels;

namespace ServicePass.Tests.Unit;

public class PeriodTests
{
    private static ServiceInput Sample() => new()
    {
        Name = "Khóa A", StartDate = new(2026, 9, 1), EndDate = new(2026, 11, 30),
        TotalFee = 3_000_000m
    };

    private static bool Valid(ServiceInput input) =>
        Validator.TryValidateObject(input, new ValidationContext(input), new List<ValidationResult>(), true) && !input.ValidateFor(0).Any();

    [Fact]
    public void LastDayIsInclusive()
    {
        var input = Sample();
        input.EndDate = input.StartDate!.Value.AddDays(-1);
        Assert.False(Valid(input));
        input.EndDate = input.StartDate;
        Assert.True(Valid(input));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1.5)]
    public void FeeMustBePositiveWholeDong(double fee)
    {
        var input = Sample();
        input.TotalFee = (decimal)fee;
        Assert.False(Valid(input));
    }

    [Fact]
    public void AmountRequiresDateAndCannotExceedFee()
    {
        var input = Sample();
        Assert.True(Valid(input));
        input.NextPaymentAmount = 400_000;
        Assert.False(Valid(input));
        input.NextDueDate = new(2026, 9, 15);
        Assert.True(Valid(input));
        input.NextPaymentAmount = input.TotalFee + 1;
        Assert.False(Valid(input));
        input.NextPaymentAmount = null;
        Assert.True(Valid(input));
    }

    [Theory]
    [InlineData(-8, "Còn hiệu lực")]
    [InlineData(-7, "Sắp hết hạn")]
    [InlineData(-1, "Sắp hết hạn")]
    [InlineData(0, "Hết hạn hôm nay")]
    [InlineData(1, "Đã hết hạn")]
    public void UsageOnLeapYearBoundary(int offset, string expected)
    {
        var end = new DateOnly(2028, 2, 29);
        Assert.Equal(expected, Deadline.Usage(end.AddDays(-30), end, end.AddDays(offset)));
    }

    [Fact]
    public void FutureServiceHasNoExpiryWarning()
    {
        var start = new DateOnly(2026, 9, 1);
        Assert.Equal("Chưa bắt đầu", Deadline.Usage(start, start, start.AddDays(-1)));
    }
}
