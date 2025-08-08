using System;
using System.Collections.Generic;

public class FinanceApp
{
    private List<Transaction> _transactions = new List<Transaction>();

    public void Run()
    {
        var account = new SavingsAccount("ACC123", 1000);

        var t1 = new Transaction(1, DateTime.Now, 100, "Groceries");
        var t2 = new Transaction(2, DateTime.Now, 200, "Utilities");
        var t3 = new Transaction(3, DateTime.Now, 50, "Entertainment");

        var mobileMoney = new MobileMoneyProcessor();
        var bankTransfer = new BankTransferProcessor();
        var crypto = new CryptoWalletProcessor();

        mobileMoney.Process(t1);
        bankTransfer.Process(t2);
        crypto.Process(t3);

        account.ApplyTransaction(t1);
        account.ApplyTransaction(t2);
        account.ApplyTransaction(t3);

        _transactions.Add(t1);
        _transactions.Add(t2);
        _transactions.Add(t3);
    }
}
