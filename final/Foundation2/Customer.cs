using System.Runtime.InteropServices;

public class Customer
{
    private string _name;
    private Address _address;

    public Customer(string name, Address address)
    {
        _name = name;
        _address = address;
    }

    public void CheckCountry()
    {
        int check = CheckCountryBool();
        if (check == 1)
        {
            Console.WriteLine("This customer resides in the USA.");
        }
        else
        {
            Console.WriteLine("This customer resides outside of the USA.");
        }
    }
    public int CheckCountryBool()
    {
        return _address.CheckAddress();
    }
    public string GetName()
    {
        return _name;
    }
    public string GetAddress()
    {
        return _address.GetAddress();
    }
}