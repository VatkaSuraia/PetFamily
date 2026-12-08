using System.Text.RegularExpressions;
using CSharpFunctionalExtensions;
using PetFamily.Domain.Shared;

namespace PetFamily.Domain.ValueObjects;

public sealed partial class Email : ValueObject
{
    private Email() { }
    
    public string Value { get; }

    private Email(string value)
    {
        Value = value;
    }
    
    public static Result<Email, Error> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return Error.Validation("email.is.invalid", "Email обязателен");

        var normalized = value.Trim().ToLowerInvariant();

        if (normalized.Length > Constants.MaxEmailLength || !EmailRegex().IsMatch(normalized))
            return Error.Validation("email.is.invalid", "Некорректный формат email");

        return new Email(normalized);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();
}