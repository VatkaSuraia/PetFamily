using CSharpFunctionalExtensions;
using PetFamily.Domain.Shared;

namespace PetFamily.Domain.ValueObjects;

// Адрес, где находится питомец
public sealed record Address
{
    private Address() {}
    
    public string City { get; }
    public string Street { get; }
    public string House { get; }

    private Address(string city, string street, string house)
    {
        City = city;
        Street = street;
        House = house;
    }
    
    public static Result<Address, Error> Create(string city, string street, string house)
    {
        if (string.IsNullOrWhiteSpace(city) || 
            string.IsNullOrWhiteSpace(street) || 
            string.IsNullOrWhiteSpace(house))
        {
            return Error.Validation("address.is.invalid", "Город, улица и дом обязательны");
        }

        var trimCity = city.Trim();
        var trimStreet = street.Trim();
        var trimHouse = house.Trim();
        
        if (trimCity.Length > Constants.MaxNameLength ||
            trimStreet.Length > Constants.MaxNameLength ||
            trimHouse.Length > Constants.MaxNameLength)
        {
            return Error.Validation("address.is.invalid", "Адрес слишком длинный");
        }


        return Result.Success<Address, Error>(new Address(trimCity, trimStreet, trimHouse));
    }
}