class Order
{
    private List<Product> _products;
    private Customer _customer;

    public Order(List<Product> products, Customer consumer)
    {
        _products = products;
        _customer = consumer;
    }

    public double TotalPrice()
    {
        double total = 0.00;
        foreach(Product product in _products)
        {
            total += product.TotalCost();
        }
        if (_customer.IsUSA())
        {
            total += 5.00;
        }
        else
        {
            total += 35.00;
        }
        return total;
    }

    public void PackingLabel()
    {
        foreach(Product product in _products)
        {
            Console.WriteLine(product.PackingLabel());
        }
    }

    public void ShippingLabel()
    {
        Console.WriteLine(_customer.ShippingLabel());
    }
}