namespace ServicePass.Web.Services;

public static class Deadline
{
    public static DateOnly TodayInVietnam(TimeProvider clock)
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Ho_Chi_Minh");
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(clock.GetUtcNow(), zone).DateTime);
    }

    public static (string Text, string Style) Payment(DateOnly? due, DateOnly today, decimal balance)
    {
        if (balance == 0) return ("Đã thanh toán đủ", "");
        if (due is null) return ("Chưa xác định hạn", "neutral");
        int days = due.Value.DayNumber - today.DayNumber;
        return days switch
        {
            < 0 => ($"Quá hạn {-days} ngày", "late"),
            0 => ("Đến hạn hôm nay", "warn"),
            <= 7 => ($"Sắp đến hạn · còn {days} ngày", "warn"),
            _ => ("Chưa đến hạn", "neutral")
        };
    }

    public static string Usage(DateOnly start, DateOnly end, DateOnly today)
    {
        if (today < start) return "Chưa bắt đầu";
        return (end.DayNumber - today.DayNumber) switch
        {
            < 0 => "Đã hết hạn",
            0 => "Hết hạn hôm nay",
            <= 7 => "Sắp hết hạn",
            _ => "Còn hiệu lực"
        };
    }
}
