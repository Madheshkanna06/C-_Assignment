namespace Day3;
using Microsoft.Extensions.Logging;

public record class AttendanceRecord(
    int StudentId,
    string StudentName,
    int DaysPresent,
    ILogger<AttendanceRecord> logger
)
{
    public static AttendanceRecord Create(
        int studentId,
        string studentName,
        int daysPresent,
        ILogger<AttendanceRecord> logger)
    {
        try
        {
            //Task - 4
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(studentId);

            ArgumentException.ThrowIfNullOrWhiteSpace(studentName);

            if (daysPresent < 0 || daysPresent > 30)
                throw new ArgumentOutOfRangeException("Invalid attendance days");

            logger.LogInformation("Attendance record created");

            return new AttendanceRecord(
                studentId, studentName, daysPresent, logger);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Attendance validation failed");

            throw new AttendanceValidationException("Invalid attendance record", ex);
        }
    }
}