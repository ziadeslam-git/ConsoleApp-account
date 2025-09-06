
// ---------------- TrustAccount ----------------
public class TrustAccount : SavingsAccount
{
    private int withdrawals = 0;
    private const int MaxWithdrawals = 3;

    public TrustAccount(string name = "Unnamed Trust", double balance = 0.0, double interestRate = 0.01)
        : base(name, balance, interestRate) { }

    public override bool Deposit(double amount)
    {
        if (amount >= 5000)
            balance += 50; // Bonus
        return base.Deposit(amount); // استخدم إيداع السيفنج أكاونت
    }

    public override bool Withdraw(double amount)
    {
        if (withdrawals >= MaxWithdrawals) return false;
        if (amount > balance * 0.2) return false;

        if (base.Withdraw(amount))
        {
            withdrawals++;
            return true;
        }
        return false;
    }

    public override string ToString()
    {
        return $"[TrustAccount: {name}, Balance: {balance}, Withdrawals: {withdrawals}/{MaxWithdrawals}]";
    }
}
