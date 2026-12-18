namespace Day2;

class PremiumVisit : Visit
{
    private PremiumVisit(Patient patient, Doctor doctor, double amount)
        : base(patient, doctor, amount) { }

    public static PremiumVisit Create(Patient patient, Doctor doctor, double amount)
        => new PremiumVisit(patient, doctor, amount);

    public override double CalculateBill() => Amount * 1.3; // 30% tax
}