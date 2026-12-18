
namespace Day3;

public partial class Report
{
    public void DisplayReport()
    {
        Console.WriteLine("Report ID: " + ReportId);
        Console.WriteLine("Student Name: " + StudentName);
        Console.WriteLine("Attendance: " + AttendancePercentage + "%");
    }

    public string GetStatus()
    {
        return AttendancePercentage >= 75
            ? "Eligible"
            : "Not Eligible";
    }
}
