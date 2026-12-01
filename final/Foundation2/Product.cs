class Product
{
    private string _name;
    private int _productID;
    private double _pricePerUnit;
    private int _quantity;

    public Product(string name, int productID, double pricePerUnit, int quantity)
    {
        _name = name;
        _productID = productID;
        _pricePerUnit = pricePerUnit;
        _quantity = quantity;
    }

    public double ProductTotal()
    {
        // computed by multiplying pricePerUnit by quantity
        return _pricePerUnit * _quantity;
    }
    public string GetName()
    {
        return _name;
    }
    public int GetID()
    {
        return _productID;
    }
    public double GetPrice()
    {
        return _pricePerUnit;
    }
    public int GetQuantity()
    {
        return _quantity;
    }
}