namespace EmployeeTimeTracker.Services
{
    using EmployeeTimeTracker.Models;

    /// <summary>
    /// Handles time zone conversions using the built-in System.TimeZoneInfo library.
    /// </summary>
    public class TimeZoneService
    {
        /// <summary>
        /// Maps an OfficeLocation to its corresponding Windows time zone ID.
        /// </summary>
        private static string GetTimeZoneId(OfficeLocation location)
        {
            return location switch
            {
                OfficeLocation.Philippines  => "Singapore Standard Time",   // UTC+8
                OfficeLocation.UnitedStates => "Eastern Standard Time",     // US Eastern
                OfficeLocation.India        => "India Standard Time",       // UTC+5:30
                _ => throw new ArgumentException($"Unsupported location: {location}")
            };
        }

        /// <summary>
        /// Returns the current date and time in the specified office location's time zone.
        /// </summary>
        public static DateTime GetCurrentTimeForLocation(OfficeLocation location)
        {
            string tzId = GetTimeZoneId(location);
            TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById(tzId);
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone);
        }

        /// <summary>
        /// Returns the friendly display name of the time zone for a location.
        /// </summary>
        public static string GetTimeZoneDisplayName(OfficeLocation location)
        {
            string tzId = GetTimeZoneId(location);
            TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById(tzId);
            return timeZone.DisplayName;
        }
    }
}
