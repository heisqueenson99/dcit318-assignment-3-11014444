using System;

public class MobileMoneyProcessor : ITransactionProcessor
{
    public void Process(Transaction transaction)
    {
        Console.WriteLine($"Mobile Money Payment: {transaction.Amount} for {transaction.Category}");
    }
}
