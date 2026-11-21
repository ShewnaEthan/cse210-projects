using System.Reflection.Emit;

public class Product
{
    private string _name;
    private string _productID;
    private double _price;
    private double _quantity;
    public Product(string name, string procductID, double price, double quantity)
    {
        _name = name;
        _productID = procductID;
        _price = price;
        _quantity = quantity;
    }
    public double GetTotal()
    {
        return Math.Round((_quantity * _price), 2);
    }
    public string GetPackingLabel()
    {
        string packingLabel = $"Product: {_name}\nID: {_productID}\nQTY: {_quantity}";
        return packingLabel;
    }
}