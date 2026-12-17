namespace ovning1;

public class Address
{
    private string _city;

    private string _street;
    


    public Address(string street, string city)
        {
            this._street = street;
            this._city = city;
        }
    
    public string GetStreet()
    {
        return this._street;
    }

    public void SetStreet(string street)
    {
        this._street = street;
    }

    public string GetCity()
    {
        return this._city;
    }

    public void SetCity(string city)
    {
        this._city = city;
    }

}

