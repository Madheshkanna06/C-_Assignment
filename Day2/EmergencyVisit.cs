namespace Day2;
class EmergencyVisit : Visit
{
    private EmergencyVisit(Patient patient, Doctor doctor, double amount)
        : base(patient, doctor, amount) { }

    public static EmergencyVisit Create(Patient patient, Doctor doctor, double amount)
        => new EmergencyVisit(patient, doctor, amount);

    public override double CalculateBill() => Amount * 1.2; // 20% tax
}