using CSharpFunctionalExtensions;
using PetFamily.Domain.Shared;

namespace PetFamily.Domain.ValueObjects;

// Адрес, где находится питомец
public sealed class Address : ValueObject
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
    
    public Result<Address, Error> Create(string city, string street, string house)
    {
        if (string.IsNullOrWhiteSpace(city) || 
            string.IsNullOrWhiteSpace(street) || 
            string.IsNullOrWhiteSpace(house))
        {
            return Error.Validation("address.is.invalid", "Город, улица и дом обязательны");
        }
        
        if (city.Trim().Length > Constants.MaxNameLength ||
            street.Trim().Length > Constants.MaxNameLength ||
            house.Trim().Length > Constants.MaxNameLength)
        {
            return Error.Validation("address.is.invalid", "Адресс слишком длинный");
        }


        return Result.Success<Address, Error>(new Address(city, street, house));
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return City;
        yield return Street;
        yield return House;
    }
}