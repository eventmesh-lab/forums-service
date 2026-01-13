using System;

namespace forums_service.Infrastructure.Services
{
    /// <summary>
    /// Servicio para obtener la fecha y hora actual.
    /// Facilita las pruebas unitarias al permitir inyectar una implementación mock.
    /// </summary>
    public interface IDateTimeService
    {
        DateTime Now { get; }
        DateTime Today { get; }
        DateTime GetDateTimeInTimeZone(TimeZoneInfo timeZone);
    }

    /// <summary>
    /// Implementación del servicio de fecha y hora usando DateTime.UtcNow.
    /// </summary>
    public class DateTimeService : IDateTimeService
    {
        public DateTime Now => DateTime.UtcNow;

        public DateTime Today => DateTime.UtcNow.Date;

        public DateTime GetDateTimeInTimeZone(TimeZoneInfo timeZone)
        {
            if (timeZone == null)
            {
                throw new ArgumentNullException(nameof(timeZone));
            }

            return TimeZoneInfo.ConvertTimeFromUtc(Now, timeZone);
        }
    }
}
