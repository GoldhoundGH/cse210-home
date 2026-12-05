using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("H2R6+92R", "Marrakech 40000","", "Morocco");
        Customer customer1 = new Customer("Bing Crosby", address1);
        Order order1 = new Order(customer1);

        Address address2 = new Address("Pier 39","San Fransisco","CA","USA");
        Customer customer2 = new Customer("Bob Hope",address2);
        Order order2 = new Order(customer2);

        Product product1 = new Product("Coffee Beans","CdE003",35.75,5);
        Product product2 = new Product("Fine Blue Gown","152304",75.5,1);
        Product product3 = new Product("Vinyl Record","RM1352-3",11,8);

        order1.AddProducts([product1,product2,product3]);

        Product product4 = new Product("Putty Knife","PS104HD",175,1);
        Product product5 = new Product("Grisi Neutral Bar Soap","B08QXTJYRX",45,4);

        order2.AddProducts([product4,product5]);

        Console.WriteLine("\n\nOrder 1 Packing Label:\n");
        Console.WriteLine(order1.PackLabel());
        Console.WriteLine("\n\nOrder 1 Shipping Label:\n");
        Console.WriteLine(order1.ShipLabel());
        Console.WriteLine("\n\nOrder 1 Total Price:\n");
        order1.DisplayCost();

        Console.WriteLine("\n\nOrder 2 Packing Label:\n");
        Console.WriteLine(order2.PackLabel());
        Console.WriteLine("\n\nOrder 2 Shipping Label:\n");
        Console.WriteLine(order2.ShipLabel());
        Console.WriteLine("\n\nOrder 2 Total Price:\n");
        order2.DisplayCost();
    }
}