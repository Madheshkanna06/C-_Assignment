
namespace Day3;

using Microsoft.Extensions.Logging;

internal class Assignment
{
    public void task1(ILogger<AttendanceRecord> logger)
    {
        try
        {
            
            AttendanceRecord record = new AttendanceRecord(101, "Madhesh", 20, logger);
            Duration duration = new Duration(2, 30);
            Console.WriteLine(record);
        }
        catch (AttendanceValidationException ex)
        {
            Console.WriteLine(ex.Message);
            Console.WriteLine("Original Error: " + ex.InnerException?.Message);
        }
    }
    
    public string task2(AttendanceRecord record)
    {
        double percentage = (record.DaysPresent / 30.0) * 100;

        return percentage switch
        {
           >= 90 => "Excellent",
           >= 75 => "Good",
           >= 60 => "Average",
           >= 40 => "Poor",
           _ => "Very Poor"
        };
    }

    public void task3()
    {
        Report report = new Report
        {
            ReportId = 1,
            StudentName = "Madhesh",
            AttendancePercentage = 85.5
        };
        report.DisplayReport();
        Console.WriteLine($"Status: {report.GetStatus()}");
    }
}
