using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the OnlineOrdering Project.");

        List<Order> orders = [];

        Order order1 = new Order();
        order1.AddCustomer("Sarah", "Kinsley", "123 Palm Street", "Smallville", "British Comombia", "Canada");
        order1.AddProduct("Sand Bag", "17-97E38", 14.99, 10);
        order1.AddProduct("Wood 2x4", "13-23E28", 3.99, 20);
        order1.AddProduct("3-inch wood screws", "27-27E929", 9.99, 1);

        orders.Add(order1);

        Order order2 = new Order();
        order2.AddCustomer("Jared", "Davidson", "625 Baker's Bulavard", "Logan", "Utah", "USA");
        order2.AddProduct("Salad 10oz", "128-18B32", 6.99, 4);
        order2.AddProduct("Ranch 16oz", "128-12B81", 2.79, 1);

        orders.Add(order2);

        Console.Clear();
        foreach (Order order in orders)
        {

            order.DisplayOrder();
            Console.WriteLine();
        }
    }
}