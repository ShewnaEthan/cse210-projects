using System.Net.Sockets;

public class Customer
{
    private string _firstName;
    private string _lastName;
    private Address _address;
    public Customer(string firstName, string lastName, string street, string city, string region, string country)
    {
        _firstName = firstName; 
        _lastName = lastName;
        _address = new Address(street, city, region, country);
    }
    public bool CheckIfInUSA()
    {
        return _address.CheckIfInUSA();
    }
    public string GetShippingLabel()
    {
        string shippingLabel = $"For: {_lastName}, {_firstName}\nShipping Address: {_address.GetAddressString()}";
        return shippingLabel;
    }
    public void DisplayCustomer()
    {
        Console.WriteLine($"{_firstName} {_lastName}");
    }
}