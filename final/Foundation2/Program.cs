using System;

class Program
{
    static void Main(string[] args)
    {
        Product product1 = new Product("Cheese", 1, 5.99, 1);
        Product product2 = new Product("Crackers", 2, 2.99, 4);
        Product product3 = new Product("Milk", 3, 3.99, 1);
        Product product4 = new Product("Donut", 4, 0.99, 12);
        Product product5 = new Product("Beef", 5, 12.99, 1);
        List<Product> productsList1 = new List<Product>();
        List<Product> productsList2 = new List<Product>();
        productsList1.Add(product1);
        productsList1.Add(product2);
        productsList1.Add(product3);
        productsList2.Add(product4);
        productsList2.Add(product5);
        
        Address address1 = new Address("500 S Center St", "Rexburg", "ID", "USA");
        Address address2 = new Address("200 W Main St", "Edmonton", "Alberta", "Canada");

        Customer customer1 = new Customer("Joe Flow", address1);
        Customer customer2 = new Customer("Hairy Mary", address2);

        Order order1 = new Order(productsList1, customer1);
        Order order2 = new Order(productsList2, customer2);

        order1.GeneratePackingLabel();
        Console.WriteLine("");
        order1.GenerateShippingLabel();
        Console.WriteLine("");
        Console.WriteLine($"Total: {order1.CalculateTotal()}");
        Console.WriteLine("");
        Console.WriteLine("");

        order2.GeneratePackingLabel();
        order2.GenerateShippingLabel();
        Console.WriteLine($"Total: {order2.CalculateTotal()}");
    }
}