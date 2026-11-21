public class  Address
{
    private string _street;
    private string _city;
    private string _region;
    private string _country;
    public Address(string street, string city, string region, string country)
    {
        _street = street;
        _city = city;
        _region = region;
        _country = country;
    }
    public string GetAddressString()
    {
        return $"{_street}, {_city}, {_region}, {_country}";
    }
    public bool CheckIfInUSA()
    {
        bool inUSA = false;
        if (_country.ToUpper() == "USA"  || _country.ToUpper() == "US" || _country.ToUpper() == "UNITED STATES")
        {
            inUSA = true;
        }
        return inUSA;
    }
}