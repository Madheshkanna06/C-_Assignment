namespace Day2;

interface IPayment
{
    double pay(Visit visit);
    void processPayment(Visit visit)
    {
        double amount = pay(visit);
        Console.WriteLine($"Payment of {amount} processed successfully.");
    }
}
class CashPayment : IPayment
{
    public double pay(Visit visit)
    {
        return visit.CalculateBill();
    }
}
 class CardPayment : IPayment
{
    public double pay(Visit visit)
    {
        return visit.CalculateBill();
    }   
}

class UPIpayment : IPayment
{
    public double pay(Visit visit)
    {
        return visit.CalculateBill();
    }
}