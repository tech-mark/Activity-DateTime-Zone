namespace EmployeeTimeTracker.Models
{
    /// <summary>
    /// Represents an employee's time-in/time-out record.
    /// Inherits from Employee to carry forward employee details.
    /// Demonstrates inheritance.
    /// </summary>
    public class TimeRecord : Employee
    {
        // ── Private fields (encapsulation) ──
        private DateTime? _timeIn;
        private DateTime? _timeOut;

        // ── Public properties ──
        public DateTime? TimeIn
        {
            get => _timeIn;
            set => _timeIn = value;
        }

        public DateTime? TimeOut
        {
            get => _timeOut;
            set => _timeOut = value;
        }

        public double TotalHours { get; private set; }
        public string Note { get; private set; } = string.Empty;

        // ── Constructor ──
        public TimeRecord(string employeeNumber, string employeeName, OfficeLocation officeLocation)
            : base(employeeNumber, employeeName, officeLocation)
        {
        }

        /// <summary>
        /// Records the time-in using the time zone associated with the employee's office location.
        /// </summary>
        public void RecordTimeIn(DateTime localTime)
        {
            TimeIn = localTime;
        }

        /// <summary>
        /// Records the time-out and computes total hours and the note.
        /// </summary>
        public void RecordTimeOut(DateTime localTime)
        {
            TimeOut = localTime;

            if (TimeIn.HasValue && TimeOut.HasValue)
            {
                // Use the HoursCalculator (abstract-class-based) to compute
                var calculator = new WorkHoursCalculator();
                TotalHours = calculator.CalculateTotalHours(TimeIn.Value, TimeOut.Value);
                Note = calculator.GenerateNote(TotalHours);
            }
        }

        /// <summary>
        /// Returns the Time-In date string in the local date format.
        /// </summary>
        public string GetTimeInDate()
        {
            return TimeIn?.ToString("MM/dd/yy") ?? "N/A";
        }

        /// <summary>
        /// Returns the Time-In time string in 12-hour format.
        /// </summary>
        public string GetTimeInTime()
        {
            return TimeIn?.ToString("hh:mm:ss tt") ?? "N/A";
        }

        /// <summary>
        /// Returns the Time-Out date string in the local date format.
        /// </summary>
        public string GetTimeOutDate()
        {
            return TimeOut?.ToString("MM/dd/yy") ?? "N/A";
        }

        /// <summary>
        /// Returns the Time-Out time string in 12-hour format.
        /// </summary>
        public string GetTimeOutTime()
        {
            return TimeOut?.ToString("hh:mm:ss tt") ?? "N/A";
        }

        /// <summary>
        /// Returns the combined date and time string for Time-In (e.g., "11/25/25 08:56:15 PM").
        /// </summary>
        public string GetTimeInDateTime()
        {
            return TimeIn?.ToString("MM/dd/yy hh:mm:ss tt") ?? "N/A";
        }

        /// <summary>
        /// Returns the combined date and time string for Time-Out.
        /// </summary>
        public string GetTimeOutDateTime()
        {
            return TimeOut?.ToString("MM/dd/yy hh:mm:ss tt") ?? "N/A";
        }
    }
}
