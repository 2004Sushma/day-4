using System;
using System.Collections.Generic;

class Transaction
{
    public string TransactionId;
    public double Amount;
}

class Program
{
    static void Main()
    {
        List<Transaction> history = new List<Transaction>();
        Dictionary<string, double> accounts = new Dictionary<string, double>();
        Queue<Transaction> pending = new Queue<Transaction>();
        Stack<Transaction> rollback = new Stack<Transaction>();
        HashSet<string> ids = new HashSet<string>();

        Console.Write("Enter Account Number: ");
        string acc = Console.ReadLine();

        Console.Write("Enter Initial Balance: ");
        double balance = double.Parse(Console.ReadLine());

        accounts[acc] = balance;

        Console.Write("Enter Transaction ID: ");
        string tid = Console.ReadLine();

        Console.Write("Enter Amount: ");
        double amount = double.Parse(Console.ReadLine());

        Transaction t1 = new Transaction
        {
            TransactionId = tid,
            Amount = amount
        };

        if (ids.Add(t1.TransactionId))
        {
            pending.Enqueue(t1);
        }
        else
        {
            Console.WriteLine("Duplicate Transaction ID");
            return;
        }

        Transaction processed = pending.Dequeue();
        history.Add(processed);
        rollback.Push(processed);

        accounts[acc] -= processed.Amount;

        Console.WriteLine("\nTransaction Processed: " + processed.TransactionId);
        Console.WriteLine("Remaining Balance: " + accounts[acc]);

        Console.ReadLine();
    }
}
