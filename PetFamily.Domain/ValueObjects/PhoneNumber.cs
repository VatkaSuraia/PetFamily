using System.Text.RegularExpressions;
using CSharpFunctionalExtensions;
using PetFamily.Domain.Shared;

namespace PetFamily.Domain.ValueObjects;

public sealed partial class PhoneNumber : ValueObject
{
    private PhoneNumber() { }
    
    public string Value { get; }

    public PhoneNumber(string value)
    {
        Value = value;
    }
    
    public static Result<PhoneNumber, Error> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return Error.Validation("phone.is.invalid", "Номер телефона не может быть пустым");

        var cleaned = value
            .Replace(" ", string.Empty)
            .Replace("-", string.Empty)
            .Replace("(", string.Empty)
            .Replace(")", string.Empty);

        if (!PhoneRegex().IsMatch(cleaned))
            return Error.Validation("phone.is.invalid", "Некорректный номер телефона");

        return new PhoneNumber(cleaned);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
    
    [GeneratedRegex(@"^(\+7|8)\d{10}$")]
    private static partial Regex PhoneRegex();
}