using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("124 Oak St", "Minneapolis", "MN", "USA");
        Customer customer1 = new Customer("Sam", address1);
        Order order1 = new Order(customer1);

        order1.AddProduct(new Product("Shampoo", "101", 8.99, 1));
        order1.AddProduct(new Product("Socks", "102", 4.50, 2));
        order1.AddProduct(new Product("Soap", "103", 3.00, 2));

        Address address2 = new Address("52 King St", "Toronto", "Ontario", "Canada");
        Customer customer2 = new Customer("Emily", address2);
        Order order2 = new Order(customer2);

        order2.AddProduct(new Product("cup", "104", 7.50, 1));
        order2.AddProduct(new Product("Blanket", "105", 15.00, 1));

        Console.WriteLine("Order 1");
        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine($"Total: ${order1.GetTotalCost():F2}");

        Console.WriteLine();

        Console.WriteLine("Order 2");
        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine($"Total: ${order2.GetTotalCost():F2}");
    }
}