using System.Runtime.InteropServices;

public class Product
{
    private string _name;
    private string _id;
    private double _price;
    private int _count;
    private double _total;
    public Product(string name, string id, double price, int count)
    {
        _name = name;
        _id = id;
        _price = price;
        _count = count;
        CalculateTotal(price,count);
    }
    private void CalculateTotal(double price, int count)
    {
        _total = price * count;
    }
    public string GetName()
    {
        return _name;
    }
    public string GetId()
    {
        return _id;
    }
    public double GetPrice()
    {
        return _price;
    }
    public int GetCount()
    {
        return _count;
    }
    public double GetTotal()
    {
        return _total;
    }
}