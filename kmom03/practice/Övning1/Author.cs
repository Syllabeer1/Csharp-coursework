namespace ovning1;

public class Author

{
    private string _name;
    private Address _address;

    public Author(string name, Address address)
    {
        this._name = name;
        this._address = address;
    }

    public string GetName()
    {
        return this._name;

    }

    public void SetName(string name)
    {
        this._name = name;
    }

    public Address GetAddress()
    {
        return this._address;
    }

    public void SetAddress(Address address)
    {
        this._address = address;
    }
    

}