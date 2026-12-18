namespace Day2;

class GeneralVisit : Visit
{
    private GeneralVisit(Patient patient, Doctor doctor, double amount)
        : base(patient, doctor, amount) { }

    public static GeneralVisit Create(Patient patient, Doctor doctor, double amount)
        => new GeneralVisit(patient, doctor, amount);

    public override double CalculateBill() => Amount * 1.1; // 10% tax
}