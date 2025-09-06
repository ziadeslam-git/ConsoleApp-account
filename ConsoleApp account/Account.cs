public class Account
{
    protected string name;
    protected double balance;

    public Account(string name = "Unnamed Account", double balance = 0.0)
    {
        this.name = name;
        this.balance = balance;
    }

    public virtual bool Deposit(double amount)
    {
        if (amount <= 0) return false;
        balance += amount;
        return true;
    }

    public virtual bool Withdraw(double amount)
    {
        if (amount > balance) return false;
        balance -= amount;
        return true;
    }

    public override string ToString()
    {
        return $"[Account: {name}, Balance: {balance}]";
    }
}
