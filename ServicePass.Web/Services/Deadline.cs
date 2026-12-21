namespace ServicePass.Web.Services;

public static class Deadline
{
    public static DateOnly TodayInVietnam(TimeProvider clock)
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Ho_Chi_Minh");
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(clock.GetUtcNow(), zone).DateTime);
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
