namespace Ordering.Domain.ValueObjects;

public class ShippingAddress
{
    public string Street { get; private set; } =default!;

    public string City { get;private set;  }=default!; 

    public string State { get;private set;  }=default!;

    public string Country { get;private set;  }=default!;

    public string ZipCode { get;private set;  }=default!;
    
    private ShippingAddress()
    {
        
    }

    public ShippingAddress(string street,string city,string state, string country,string zipCode)
    {
         if (string.IsNullOrWhiteSpace(street))
            throw new ArgumentException("Street cannot be empty");

        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City cannot be empty");

        if (string.IsNullOrWhiteSpace(state))
            throw new ArgumentException("State cannot be empty");

        if (string.IsNullOrWhiteSpace(country))
            throw new ArgumentException("Country cannot be empty");

        if (string.IsNullOrWhiteSpace(zipCode))
            throw new ArgumentException("ZipCode cannot be empty");
        this.Street = street;
        this.City = city;
        this.State = state;
        this.Country = country;
        this.ZipCode = zipCode;
    }
}
