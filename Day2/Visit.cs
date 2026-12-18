namespace Day2;

abstract class Visit
{
    public Patient Patient { get; }
    public Doctor Doctor { get; }
    protected double Amount { get; }

    protected Visit(Patient patient, Doctor doctor, double amount)
    {
        Patient = patient;
        Doctor = doctor;
        Amount = amount;
    }

    public abstract double CalculateBill();


    public double CalculateBill(double discountPercent)
    {
        double baseBill = CalculateBill();
        return baseBill - (baseBill * (discountPercent / 100.0));
    }

    public static Visit CreateVisit(string type, Patient patient, Doctor doctor, double amount)
    {
        string normalizedType = type.ToLower();

        if (normalizedType == "general")
        {
            return GeneralVisit.Create(patient, doctor, amount);
        }
        else if (normalizedType == "emergency")
        {
            return EmergencyVisit.Create(patient, doctor, amount);
        }
        else if (normalizedType == "premium")
        {
            return PremiumVisit.Create(patient, doctor, amount);
        }
        else
        {
            throw new ArgumentException("Invalid visit type");
        }
    }
    public static void billSummary(Visit visit)
    {
        Console.WriteLine($"Patient: {visit.Patient.Name}, Doctor: {visit.Doctor.Name}, Bill: {visit.CalculateBill()}");
    }
}