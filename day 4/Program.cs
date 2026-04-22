using System;
using System.Collections.Generic;

class Order
{
    public int OrderId;
    public string ProductName;
    public double Price;
}

class Customer
{
    public int CustomerId;
    public string Name;
}

class Program
{
    static void Main()
    {
        List<Order> orders = new List<Order>();
        Dictionary<int, Customer> customers = new Dictionary<int, Customer>();
        HashSet<string> categories = new HashSet<string>();
        Queue<Order> orderQueue = new Queue<Order>();
        Stack<string> status = new Stack<string>();

        Console.Write("Enter Customer ID: ");
        int cid = int.Parse(Console.ReadLine());

        Console.Write("Enter Customer Name: ");
        string cname = Console.ReadLine();

        customers[cid] = new Customer { CustomerId = cid, Name = cname };

        Console.Write("Enter Order ID: ");
        int oid = int.Parse(Console.ReadLine());

        Console.Write("Enter Product Name: ");
        string pname = Console.ReadLine();

        Console.Write("Enter Price: ");
        double price = double.Parse(Console.ReadLine());

        Order order = new Order
        {
            OrderId = oid,
            ProductName = pname,
            Price = price
        };

        orders.Add(order);

        Console.Write("Enter Category: ");
        categories.Add(Console.ReadLine());

        orderQueue.Enqueue(order);
        status.Push("Order Placed");

        Console.WriteLine("\nProcessing Order: " + orderQueue.Dequeue().ProductName);
        Console.WriteLine("Last Status: " + status.Pop());

        Console.ReadLine();
    }
}