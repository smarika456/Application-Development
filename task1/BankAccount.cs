public class BankAccount
{
    // Private fields
    private string accountNumber;
    private double balance;

    // Constructor: account number is passed here
    public BankAccount(string accountNumber, double initialBalance)
    {
        this.accountNumber = accountNumber;
        Balance = initialBalance;
    }

    // Read-only property (get only, no set)
    public string AccountNumber
    {
        get { return accountNumber; }
    }

    // Balance property: public get, private set, rejects 0 and negative values
    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value > 0)
            {
                balance = value;
            }
            else
            {
                Console.WriteLine("Balance must be greater than 0.");
            }
        }
    }

    // Deposit method with validation
    public void Deposit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Deposit amount must be positive.");
            return;
        }

        Balance = balance + amount;
        Console.WriteLine($"Deposited: {amount}");
    }

    // Withdraw method with validation
    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Withdraw amount must be positive.");
            return;
        }

        if (amount >= balance)
        {
            Console.WriteLine("Insufficient balance.");
            return;
        }

        Balance = balance - amount;
        Console.WriteLine($"Withdrew: {amount}");
    }
}