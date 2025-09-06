
// ---------------- SavingsAccount ----------------
public class SavingsAccount : Account
{
    protected double interestRate;

    public SavingsAccount(string name = "Unnamed Savings", double balance = 0.0, double interestRate = 0.01)
        : base(name, balance)
    {
        this.interestRate = interestRate;
    }

    public override bool Deposit(double amount)
    {
        if (base.Deposit(amount))
        {
            balance += amount * interestRate; // أضف الفائدة
            return true;
        }
        return false;
    }

    public override string ToString()
    {
        return $"[SavingsAccount: {name}, Balance: {balance}, Interest: {interestRate * 100}%]";
    }
}
