using System;

namespace ForumsService.Infrastructure.Services
{
    public class DateTimeService
    {
        public DateTime Now => DateTime.UtcNow;

        public DateTime Today => DateTime.UtcNow.Date;

        public DateTime GetDateTimeInTimeZone(TimeZoneInfo timeZone)
        {
            return TimeZoneInfo.ConvertTimeFromUtc(Now, timeZone);
        }
    }
}