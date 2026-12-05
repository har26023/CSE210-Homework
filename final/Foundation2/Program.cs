using System;

class Program
{
    static void Main(string[] args)
    {
        Order padres = new Order(
            new List<Product>
            {
                new Product("Padres 9FORTY A-Frame Snapback", "SD-940", 34.99, 50),
                new Product("City Connect Jersey", "SD-CC26", 134.99, 20)
            },
            new Customer("AJ Preller", new Address("100 Park Blvd","San Diego","CA","USA"))
        );
        Order pechanga = new Order(
            new List<Product>
            {
                new Product("Glass Pane", "GLS-PNE", 500.00, 40),
                new Product("Cement Bag", "Cmnt-Bag", 45.50, 200)
            },
            new Customer("Patricia Townley", new Address("45000 Pechanga Pkwy #45000","Temecula","CA","USA"))
        );
        Order edmontonMall = new Order(
            new List<Product>
            {
                new Product("Maple Syrup", "SYR-140", 5.37, 500),
                new Product("Canadian Flag", "CAN-FLG", 10.79, 50)
            },
            new Customer("Anthony Muma", new Address("8882 170 St NW","Edmonton","AB","Canada"))
        );
        
        List<Order> orders = new List<Order>{padres, pechanga, edmontonMall};
        foreach (Order order in orders)
        {
            order.PackingLabel();
            order.ShippingLabel();
            Console.WriteLine($"Total: ${order.TotalPrice()}\n");
        }
    }
}