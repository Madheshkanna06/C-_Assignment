public class AttendanceValidationException : Exception
{
    public AttendanceValidationException(
        string message, Exception innerException)
        : base(message, innerException)
    {
    }
}