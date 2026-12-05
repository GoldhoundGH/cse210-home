public class Order
{
    private List<Product> _products;
    private Customer _customer;
    private double _cost;

    public Order (Customer customer)
    {
        _products = new List<Product>();
        _customer = customer;
        _cost = 0;
    }
    public void AddProducts(List<Product> products)
    {
        foreach (Product product in products)
        {
            _products.Add(product);
        }
        Calculate();
    }
    private void Calculate()
    {
        double cost = 0;
        foreach (Product product in _products)
        {
            cost += product.GetTotal();
        }
        _cost = cost + CheckShipping();
    }
    private int CheckShipping()
    {
        if (_customer.CheckCountryBool() == 1)
        {
            return 5;
        }
        return 35;
    }
    public string GetCustomerName()
    {
        return _customer.GetName();
    }
    public string GetCustomerAddress()
    {
        return _customer.GetAddress();
    }
    public double GetCost()
    {
        return _cost;
    }
    public string PackLabel()
    {
        string label = "";

        foreach (Product product in _products)
        {
            // Console.WriteLine($"{product.GetName()} ({product.GetId()}): {product.GetCount()} units");
            label += $"{product.GetName()} ({product.GetId()}): {product.GetCount()} units\n";
        }
        return label;
    }
    public string ShipLabel()
    {
        // Console.WriteLine($"Ship to: {GetCustomerName()}\nAddress: {GetCustomerAddress()}");
        return $"Ship to: {GetCustomerName()}\nAddress: {GetCustomerAddress()}";
    }
    public void DisplayCost()
    {
        Console.WriteLine($"Total: ${Math.Round(GetCost(),2)}\n\n\n");
    }
}