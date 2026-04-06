namespace EmployeeTimeTracker.Models
{
    /// <summary>
    /// Concrete implementation of HoursCalculator.
    /// Inherits from the abstract class and provides the actual computation logic.
    /// </summary>
    public class WorkHoursCalculator : HoursCalculator
    {
        /// <summary>
        /// Calculates total hours worked (rounded to 2 decimal places).
        /// </summary>
        public override double CalculateTotalHours(DateTime timeIn, DateTime timeOut)
        {
            TimeSpan duration = timeOut - timeIn;
            return Math.Round(duration.TotalHours, 2);
        }

        /// <summary>
        /// Generates a note comparing total hours to the 9-hour standard.
        /// </summary>
        public override string GenerateNote(double totalHours)
        {
            if (Math.Abs(totalHours - StandardWorkHours) < 0.01)
            {
                // Exactly 9 hours
                return string.Empty;
            }
            else if (totalHours < StandardWorkHours)
            {
                double hoursLeft = Math.Round(StandardWorkHours - totalHours, 2);
                return $"Early Out. Hours left: {hoursLeft} hours";
            }
            else
            {
                double hoursExtended = Math.Round(totalHours - StandardWorkHours, 2);
                return $"Overtime. Hours extended: {hoursExtended} hours";
            }
        }
    }
}
