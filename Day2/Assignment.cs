namespace Day2;

internal class Assignment
{
    static Patient patient = new Patient("Aarav", 32, "Male");
    static Doctor doctor = new Doctor("Dr. Meera", "General Medicine");

    static Visit generalVisit = Visit.CreateVisit("general", patient, doctor, 100);
    static Visit emergencyVisit = Visit.CreateVisit("emergency", patient, doctor, 200);
    static Visit premiumVisit = Visit.CreateVisit("premium", patient, doctor, 300);
    public static void Task1()
    {
        Console.WriteLine($"{generalVisit.Patient.Name} with {generalVisit.Doctor.Name} -> General Bill: {generalVisit.CalculateBill()}");
        Console.WriteLine($"Emergency Bill: {emergencyVisit.CalculateBill()}");
        Console.WriteLine($"Premium Bill: {premiumVisit.CalculateBill()}");
    }

    public static void Task2()
    {
        Console.WriteLine($"General Bill (10% discount): {generalVisit.CalculateBill(10)}");
        Console.WriteLine($"Emergency Bill (15% discount): {emergencyVisit.CalculateBill(15)}");
        Console.WriteLine($"Premium Bill (20% discount): {premiumVisit.CalculateBill(20)}");
    }
    

    // task-3
    // this keyword is used to refer to the current instance of a class. 
    // It is commonly used in constructors, methods, and property setters to distinguish between class fields and parameters with the same name. 
    // For example, in a constructor, you might use this.fieldName = fieldName; to assign a parameter value to a class field.
    //base keyword is used to refer to the base class of the current instance.
    // It is often used to call base class constructors, methods, or access base class members
    //For example, in a derived class constructor, you might use base(parameter) to call the base class constructor with specific parameters.

    //Instance constructors are used to initialize instance members of a class when an object is created.
    //Each object gets its own instance constructor execution,called for every instance of the class.
    //Object-level scope, called explicitly when creating an object.
    //A static constructor executes automatically only once per type, before the type is first used in a way that requires static initialization.
    //Called Automatically, have class-level scope.
    public static void Task4()
    {
        IPayment cashPayment = new CashPayment();
        cashPayment.processPayment(generalVisit);

        IPayment cardPayment = new CardPayment();
        cardPayment.processPayment(emergencyVisit);

        IPayment upiPayment = new UPIpayment();
        upiPayment.processPayment(premiumVisit);
    }
    public static void Task5()
    {
        Visit[] visits =
        {
            generalVisit,
            emergencyVisit,
            premiumVisit
        };

        foreach (Visit visit in visits)
        {
           Visit.billSummary(visit);
        }
        // Inheritance is wrongly used when there is no genuine IS-A relationship between two classes. 
        // For example, making Doctor inherit from Patient is incorrect because a doctor is not a patient. 
        // Instead, separate classes and composition should be used to represent their relationship. 
        // This avoids unnecessary coupling and improves maintainability.
    }
}