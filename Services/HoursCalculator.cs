namespace EmployeeTimeTracker.Models
{
    /// <summary>
    /// Abstract class for mathematical computations related to work hours.
    /// Demonstrates the use of abstract classes as required.
    /// </summary>
    public abstract class HoursCalculator
    {
        /// <summary>
        /// The standard number of required work hours per shift.
        /// </summary>
        protected const double StandardWorkHours = 9.0;

        /// <summary>
        /// Calculates the total number of hours between two DateTime values.
        /// </summary>
        public abstract double CalculateTotalHours(DateTime timeIn, DateTime timeOut);

        /// <summary>
        /// Generates a note based on the total hours worked vs. the standard.
        /// </summary>
        public abstract string GenerateNote(double totalHours);
    }
}
