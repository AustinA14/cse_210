class Customer
{
    private string _name;
    private Address _address;

    public Customer(string name, Address address)
    {
        _name = name;
        _address = address;
    }

    public bool DetermineCountry()
    {
        // return true if they live in USA, call method from Address class
        return _address.DetermineIfUSA();
    }
    public string GetName()
    {
        return _name;
    }
    public string GetAddress()
    {
        return _address.ReturnAddress();
    }
}