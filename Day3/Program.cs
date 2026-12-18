using Microsoft.Extensions.Logging;

namespace Day3;

class Program
{
    static void Main(string[] args)
    {
        //int n=100;

        // // Using the extension methods defined in IntExtenstion
        // Console.WriteLine(IntExtenstion.IsEven(n));
        // Console.WriteLine(IntExtenstion.Square(n));

        // //Using the extension methods defined in IntExtensionC_14
        // Console.WriteLine(n.IsEven());
        // Console.WriteLine(n.Square());
        // Console.WriteLine(int.IsPositive(n));
        // Console.WriteLine(int.RandomXI());
        using ILoggerFactory factory = LoggerFactory.Create(builder => builder.AddConsole());

        ILogger<AttendanceRecord> logger = factory.CreateLogger<AttendanceRecord>();

        Assignment assignment = new Assignment();
        assignment.task1(logger);
        assignment.task2(new AttendanceRecord(101, "Madhesh", 20,logger));
        assignment.task2(new AttendanceRecord(102, "Arun", 20,logger));
        assignment.task3();
    }
}
