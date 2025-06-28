using Scheduler.Models;

namespace Scheduler.Services
{
    /// <summary>
    /// Sample data service for initializing test data
    /// </summary>
    public class SampleDataService
    {
        private readonly DatabaseService _databaseService;

        public SampleDataService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        /// <summary>
        /// Initialize sample data
        /// </summary>
        public async Task InitializeSampleDataAsync()
        {
            try
            {
                // Check if data already exists
                var existingEmployers = await _databaseService.GetEmployersAsync();
                if (existingEmployers.Any())
                    return; // Data already exists, no need to initialize

                // Create sample employers
                var employers = new List<Employer>
                {
                    new Employer
                    {
                        Name = "UberEats Delivery",
                        HourlyRate = 15.00m,
                        Color = "#FFB800",
                        WorkLocation = "Downtown Area",
                        ContactInfo = "Delivery Hub: Main Street Station",
                        PaymentCycleDays = 7
                    },
                    new Employer
                    {
                        Name = "Rideshare Driver",
                        HourlyRate = 25.00m,
                        Color = "#FF6600",
                        WorkLocation = "Citywide",
                        ContactInfo = "Driver Support Center",
                        PaymentCycleDays = 14
                    },
                    new Employer
                    {
                        Name = "Private Tutoring",
                        HourlyRate = 80.00m,
                        Color = "#4CAF50",
                        WorkLocation = "Student Homes",
                        ContactInfo = "Ms. Johnson 555-0123",
                        PaymentCycleDays = 30
                    }
                };

                // Save employer data
                foreach (var employer in employers)
                {
                    await _databaseService.SaveEmployerAsync(employer);
                }

                // Re-fetch saved employers (to get IDs)
                var savedEmployers = await _databaseService.GetEmployersAsync();

                // Create sample shifts
                var shifts = new List<Shift>();
                var today = DateTime.Today;

                // Today's shifts
                shifts.Add(new Shift
                {
                    EmployerId = savedEmployers[0].Id, // UberEats Delivery
                    StartTime = today.AddHours(9),
                    EndTime = today.AddHours(12),
                    Description = "Lunch Rush Delivery",
                    Location = "Downtown Business District",
                    Status = ShiftStatus.Scheduled,
                    EstimatedHours = 3
                });

                shifts.Add(new Shift
                {
                    EmployerId = savedEmployers[0].Id, // UberEats Delivery
                    StartTime = today.AddHours(17),
                    EndTime = today.AddHours(20),
                    Description = "Dinner Rush Delivery",
                    Location = "Downtown Business District",
                    Status = ShiftStatus.Scheduled,
                    EstimatedHours = 3
                });

                // Tomorrow's shifts
                var tomorrow = today.AddDays(1);
                shifts.Add(new Shift
                {
                    EmployerId = savedEmployers[1].Id, // Rideshare Driver
                    StartTime = tomorrow.AddHours(20),
                    EndTime = tomorrow.AddHours(24),
                    Description = "Night Rideshare Service",
                    Location = "City Area",
                    Status = ShiftStatus.Scheduled,
                    EstimatedHours = 4
                });

                shifts.Add(new Shift
                {
                    EmployerId = savedEmployers[2].Id, // Private Tutoring
                    StartTime = tomorrow.AddHours(14),
                    EndTime = tomorrow.AddHours(16),
                    Description = "Math Tutoring Session",
                    Location = "Student's Home",
                    Status = ShiftStatus.Scheduled,
                    EstimatedHours = 2
                });

                // Day after tomorrow shifts
                var dayAfterTomorrow = today.AddDays(2);
                shifts.Add(new Shift
                {
                    EmployerId = savedEmployers[0].Id, // UberEats Delivery
                    StartTime = dayAfterTomorrow.AddHours(11),
                    EndTime = dayAfterTomorrow.AddHours(14),
                    Description = "Weekend Lunch Delivery",
                    Location = "Downtown Business District",
                    Status = ShiftStatus.Scheduled,
                    EstimatedHours = 3
                });

                // Save shift data
                foreach (var shift in shifts)
                {
                    await _databaseService.SaveShiftAsync(shift);
                }

                System.Diagnostics.Debug.WriteLine("Sample data initialization completed");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to initialize sample data: {ex.Message}");
            }
        }
    }
}
