namespace EmployeeTimeTracker.Models
{
    /// <summary>
    /// Represents an employee with encapsulated properties.
    /// Demonstrates encapsulation via private fields and public properties.
    /// </summary>
    public class Employee
    {
        // ── Private fields (encapsulation) ──
        private string _employeeNumber;
        private string _employeeName;
        private OfficeLocation _officeLocation;

        // ── Public properties ──
        public string EmployeeNumber
        {
            get => _employeeNumber;
            set => _employeeNumber = value ?? throw new ArgumentNullException(nameof(value));
        }

        public string EmployeeName
        {
            get => _employeeName;
            set => _employeeName = value ?? throw new ArgumentNullException(nameof(value));
        }

        public OfficeLocation OfficeLocation
        {
            get => _officeLocation;
            set => _officeLocation = value;
        }

        // ── Constructor ──
        public Employee(string employeeNumber, string employeeName, OfficeLocation officeLocation)
        {
            _employeeNumber = employeeNumber ?? throw new ArgumentNullException(nameof(employeeNumber));
            _employeeName = employeeName ?? throw new ArgumentNullException(nameof(employeeName));
            _officeLocation = officeLocation;
        }

        public override string ToString()
        {
            return $"{EmployeeName} ({EmployeeNumber}) - {OfficeLocation}";
        }
    }
}
