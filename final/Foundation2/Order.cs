class Order
{
    private List<Product> _products;
    private Customer _customer;

    public Order(List<Product> products, Customer customer)
    {
        _products = products;
        _customer = customer;
    }

    public double CalculateTotal()
    {
        // sum of the total cost of each product + one-time shipping cost
        // shipping in USA is $5, and $35 for everywhere else
        int shipping = 5;
        double totalPrice = 0;
        foreach (Product product in _products)
        {
            totalPrice += product.ProductTotal();
        }
        if (_customer.DetermineCountry() == false)
        {
            shipping = 35;
        }
        return Math.Round(totalPrice + shipping, 2);
    }
    public void GeneratePackingLabel()
    {
        // list the name & product id of each product in the order
        foreach(Product product in _products)
        {
            Console.WriteLine($"Product: {product.GetName()} - ID: {product.GetID()}");
        }
    }
    public void GenerateShippingLabel()
    {
        // list the name & address of the customer
        Console.WriteLine($"{_customer.GetName()} \n{_customer.GetAddress()}");
    }
}