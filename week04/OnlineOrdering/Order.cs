public class Order
{
    private Customer _customer;
    private List<Product> _products = [];
    public void AddCustomer(string firstname, string lastname, string street, string city, string region, string country)
    {
        _customer = new Customer(firstname, lastname, street, city, region, country);
    }
    public void AddProduct(string name, string procductID, double price, double quantity)
    {
        Product product = new Product(name, procductID, price, quantity);
        _products.Add(product);
    }
    public void DisplayOrder()
    {
        Console.WriteLine($"Order For: ");
        _customer.DisplayCustomer();
        Console.WriteLine($"Shipping Label:");
        Console.WriteLine(_customer.GetShippingLabel());
        Console.WriteLine();
        Console.WriteLine("Packing Label: ");
        double subTotal = 0;
        foreach (Product product in _products)
        {
            Console.WriteLine(product.GetPackingLabel());
            subTotal += product.GetTotal();
        }
        Console.WriteLine($"Subtotal: ${subTotal}");
        Console.WriteLine($"Shipping cost: ${GetShippingCost()}");
        double total = subTotal + GetShippingCost();
        Console.WriteLine($"Total: ${total}");
    }
    public double GetShippingCost()
    {
        double shippingCost = 35;
        if (_customer.CheckIfInUSA())
        {
            shippingCost = 5;
        }
        return shippingCost;
    }
}