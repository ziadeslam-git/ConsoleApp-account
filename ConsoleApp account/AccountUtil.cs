
// ---------------- AccountUtil ----------------
public static class AccountUtil
{
    public static void Display(IEnumerable<Account> accounts)
    {
        foreach (var acc in accounts)
            Console.WriteLine(acc);
    }

    public static void Deposit(IEnumerable<Account> accounts, double amount)
    {
        foreach (var acc in accounts)
            acc.Deposit(amount);
    }

    public static void Withdraw(IEnumerable<Account> accounts, double amount)
    {
        foreach (var acc in accounts)
            acc.Withdraw(amount);
    }
}
