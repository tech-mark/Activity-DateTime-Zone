using EmployeeTimeTracker.Models;
using EmployeeTimeTracker.Services;

namespace EmployeeTimeTracker
{
    /// <summary>
    /// Main program class – console-based Employee Time-In / Time-Out system.
    /// All logs are stored in a Dictionary named "Employee Timein-TimeOut Record".
    /// </summary>
    class Program
    {
        // ── Dictionary: "Employee Timein-TimeOut Record" ──
        // Key   = Employee Number (string)
        // Value = TimeRecord object
        static Dictionary<string, TimeRecord> EmployeeTimeinTimeOutRecord = new Dictionary<string, TimeRecord>();

        static void Main(string[] args)
        {
            Console.Title = "Employee Time-In / Time-Out System";
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine(" Employee Time-In / Time-Out System");
                Console.WriteLine("========================================");
                Console.WriteLine();
                Console.WriteLine("[1] Time In");
                Console.WriteLine("[2] Time Out");
                Console.WriteLine("[3] View All Records");
                Console.WriteLine("[4] View Record by Employee Number");
                Console.WriteLine("[5] Exit");
                Console.WriteLine();
                Console.Write("Select an option: ");

                string? choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1":
                        HandleTimeIn();
                        break;
                    case "2":
                        HandleTimeOut();
                        break;
                    case "3":
                        ViewAllRecords();
                        break;
                    case "4":
                        ViewRecordByEmployeeNumber();
                        break;
                    case "5":
                        running = false;
                        Console.Clear();
                        Console.WriteLine("\nThank you for using the Employee Time-In / Time-Out System. Goodbye!\n");
                        break;
                    default:
                        Console.WriteLine("\nInvalid option. Please try again.");
                        Pause();
                        break;
                }
            }
        }

        // ═══════════════════════════════════════════════════════════════
        //  TIME IN
        // ═══════════════════════════════════════════════════════════════
        static void HandleTimeIn()
        {
            Console.Clear();

            // 1. Employee Number
            Console.WriteLine("Employee Number:");
            string? empNumber = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(empNumber))
            {
                Console.WriteLine("Employee Number cannot be empty.");
                Pause();
                return;
            }

            // Check if already timed in
            if (EmployeeTimeinTimeOutRecord.ContainsKey(empNumber))
            {
                Console.WriteLine($"\nEmployee {empNumber} has already timed in.");
                Pause();
                return;
            }

            // 2. Employee Name
            Console.WriteLine("Enter Employee Name:");
            string? empName = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(empName))
            {
                Console.WriteLine("Employee Name cannot be empty.");
                Pause();
                return;
            }

            // 3. Office Location (accepts text: Philippines, United States, India)
            OfficeLocation? location = GetOfficeLocationFromUser();
            if (location == null) return;

            // 4. Record Time In using the location's time zone
            DateTime localNow = TimeZoneService.GetCurrentTimeForLocation(location.Value);

            TimeRecord record = new TimeRecord(empNumber, empName, location.Value);
            record.RecordTimeIn(localNow);

            // 5. Save to dictionary
            EmployeeTimeinTimeOutRecord[empNumber] = record;

            // 6. Display confirmation (matches sample output)
            Console.WriteLine();
            Console.WriteLine("You clocked in at:");
            Console.WriteLine($"Date:{record.GetTimeInDate()}");
            Console.WriteLine($"Time: {record.GetTimeInTime()}");
            Console.WriteLine();

            // Employee Log summary
            Console.WriteLine("Employee Log:");
            Console.WriteLine($"Name:{record.EmployeeName}");
            Console.WriteLine($"Location:{GetLocationDisplayName(record.OfficeLocation)}");
            Console.WriteLine($"Time-In:{record.GetTimeInDateTime()}");

            Pause();
        }

        // ═══════════════════════════════════════════════════════════════
        //  TIME OUT
        // ═══════════════════════════════════════════════════════════════
        static void HandleTimeOut()
        {
            Console.Clear();

            // 1. Employee Number
            Console.WriteLine("Employee Number:");
            string? empNumber = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(empNumber))
            {
                Console.WriteLine("Employee Number cannot be empty.");
                Pause();
                return;
            }

            // Check if the employee has timed in
            if (!EmployeeTimeinTimeOutRecord.ContainsKey(empNumber))
            {
                Console.WriteLine($"\nNo Time-In record found for Employee {empNumber}.");
                Pause();
                return;
            }

            TimeRecord record = EmployeeTimeinTimeOutRecord[empNumber];

            // Check if already timed out
            if (record.TimeOut.HasValue)
            {
                Console.WriteLine($"\nEmployee {empNumber} has already timed out.");
                Pause();
                return;
            }

            // 2. Record Time Out using the location's time zone
            DateTime localNow = TimeZoneService.GetCurrentTimeForLocation(record.OfficeLocation);
            record.RecordTimeOut(localNow);

            // 3. Display confirmation
            Console.WriteLine();
            Console.WriteLine("You clocked out at:");
            Console.WriteLine($"Date:{record.GetTimeOutDate()}");
            Console.WriteLine($"Time: {record.GetTimeOutTime()}");
            Console.WriteLine();

            // Employee Log summary
            Console.WriteLine("Employee Log:");
            Console.WriteLine($"Name:{record.EmployeeName}");
            Console.WriteLine($"Location:{GetLocationDisplayName(record.OfficeLocation)}");
            Console.WriteLine($"Time-In:{record.GetTimeInDateTime()}");
            Console.WriteLine($"Time-Out:{record.GetTimeOutDateTime()}");
            Console.WriteLine($"Total Number of Hours:{record.TotalHours} hours");

            if (!string.IsNullOrEmpty(record.Note))
            {
                Console.WriteLine($"Note: {record.Note}");
            }
            else
            {
                Console.WriteLine("Note:");
            }

            Pause();
        }

        // ═══════════════════════════════════════════════════════════════
        //  VIEW ALL RECORDS
        // ═══════════════════════════════════════════════════════════════
        static void ViewAllRecords()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine(" Employee Timein-TimeOut Record");
            Console.WriteLine("========================================");
            Console.WriteLine();

            if (EmployeeTimeinTimeOutRecord.Count == 0)
            {
                Console.WriteLine("No records found.");
                Pause();
                return;
            }

            int index = 1;
            foreach (var kvp in EmployeeTimeinTimeOutRecord)
            {
                Console.WriteLine($"--- Record #{index} ---");
                PrintSingleRecord(kvp.Value);
                Console.WriteLine();
                index++;
            }

            Pause();
        }

        // ═══════════════════════════════════════════════════════════════
        //  VIEW RECORD BY EMPLOYEE NUMBER
        // ═══════════════════════════════════════════════════════════════
        static void ViewRecordByEmployeeNumber()
        {
            Console.Clear();
            Console.Write("Enter Employee Number to search: ");
            string? empNumber = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(empNumber))
            {
                Console.WriteLine("Employee Number cannot be empty.");
                Pause();
                return;
            }

            if (!EmployeeTimeinTimeOutRecord.ContainsKey(empNumber))
            {
                Console.WriteLine($"\nNo record found for Employee {empNumber}.");
                Pause();
                return;
            }

            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine(" Employee Timein-TimeOut Record");
            Console.WriteLine("========================================");
            Console.WriteLine();

            PrintSingleRecord(EmployeeTimeinTimeOutRecord[empNumber]);

            Pause();
        }

        // ═══════════════════════════════════════════════════════════════
        //  HELPER METHODS
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Prompts the user to enter an office location by name.
        /// Accepts: Philippines, United States, India (case-insensitive).
        /// Returns null if the input is invalid.
        /// </summary>
        static OfficeLocation? GetOfficeLocationFromUser()
        {
            Console.WriteLine("Which office are you located?");
            string? locInput = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(locInput))
            {
                Console.WriteLine("Location cannot be empty.");
                Pause();
                return null;
            }

            // Case-insensitive match
            switch (locInput.ToLower())
            {
                case "philippines":
                    return OfficeLocation.Philippines;
                case "united states":
                    return OfficeLocation.UnitedStates;
                case "india":
                    return OfficeLocation.India;
                default:
                    Console.WriteLine("Invalid location. Please enter: Philippines, United States, or India.");
                    Pause();
                    return null;
            }
        }

        /// <summary>
        /// Returns a human-friendly display name for the office location.
        /// </summary>
        static string GetLocationDisplayName(OfficeLocation location)
        {
            return location switch
            {
                OfficeLocation.Philippines  => "Philippines",
                OfficeLocation.UnitedStates => "United States",
                OfficeLocation.India        => "India",
                _ => location.ToString()
            };
        }

        /// <summary>
        /// Prints a single TimeRecord in the Employee Log format.
        /// </summary>
        static void PrintSingleRecord(TimeRecord record)
        {
            Console.WriteLine($"Employee Number:{record.EmployeeNumber}");
            Console.WriteLine($"Name:{record.EmployeeName}");
            Console.WriteLine($"Location:{GetLocationDisplayName(record.OfficeLocation)}");
            Console.WriteLine($"Time-In:{record.GetTimeInDateTime()}");

            if (record.TimeOut.HasValue)
            {
                Console.WriteLine($"Time-Out:{record.GetTimeOutDateTime()}");
                Console.WriteLine($"Total Number of Hours:{record.TotalHours} hours");

                if (!string.IsNullOrEmpty(record.Note))
                {
                    Console.WriteLine($"Note: {record.Note}");
                }
                else
                {
                    Console.WriteLine("Note:");
                }
            }
            else
            {
                Console.WriteLine("Time-Out: Not yet recorded");
            }
        }

        /// <summary>
        /// Pauses the console until the user presses a key.
        /// </summary>
        static void Pause()
        {
            Console.WriteLine();
            Console.Write("Press any key to continue...");
            Console.ReadKey(true);
        }
    }
}
