using System;

class Program
{
    static void Main(string[] args)
    {
        

        Address address1 = new Address("123 Main Street","Phoenix","Arizona","USA");

        Customer customer1 =
            new Customer("John Smith", address1);

        Order order1 = new Order(customer1);

        order1.AddProduct(
            new Product("Keyboard", "P101", 30, 2));

        order1.AddProduct(
            new Product("Mouse", "P102", 15, 1));

        order1.AddProduct(
            new Product("Monitor", "P103", 200, 1));

        // ORDER 2 (Outside USA)

        Address address2 = new Address(
            "45 Moi Avenue",
            "Nairobi",
            "Nairobi County",
            "Kenya");

        Customer customer2 =
            new Customer("Raila Oliech", address2);

        Order order2 = new Order(customer2);

        order2.AddProduct(
            new Product("Laptop", "P201", 800, 1));

        order2.AddProduct(
            new Product("Headphones", "P202", 50, 2));

        order2.AddProduct(
            new Product("USB Drive", "P203", 10, 3));

       

        Console.WriteLine("ORDER 1");
        Console.WriteLine();

        Console.WriteLine("Packing Label:");
        Console.WriteLine(order1.GetPackingLabel());

        Console.WriteLine("Shipping Label:");
        Console.WriteLine(order1.GetShippingLabel());

        Console.WriteLine(
            $"Total Cost: ${order1.CalculateTotalCost()}");

        Console.WriteLine("\n=========================\n");

       

        Console.WriteLine("ORDER 2");
        Console.WriteLine();

        Console.WriteLine("Packing Label:");
        Console.WriteLine(order2.GetPackingLabel());

        Console.WriteLine("Shipping Label:");
        Console.WriteLine(order2.GetShippingLabel());

        Console.WriteLine(
            $"Total Cost: ${order2.CalculateTotalCost()}");
    }
}