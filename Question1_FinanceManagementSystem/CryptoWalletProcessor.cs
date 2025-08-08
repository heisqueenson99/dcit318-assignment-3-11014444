using System;

public class CryptoWalletProcessor : ITransactionProcessor
{
    public void Process(Transaction transaction)
    {
        Console.WriteLine($"Crypto Payment: {transaction.Amount} for {transaction.Category}");
    }
}
