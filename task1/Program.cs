BankAccount acc = new BankAccount("ACC001", 1000);

Console.WriteLine("Account Number: " + acc.AccountNumber);

acc.Deposit(500);
acc.Withdraw(300);

Console.WriteLine("Remaining Balance: " + acc.Balance);Console.WriteLine("Hello, World!");