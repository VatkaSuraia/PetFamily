using CSharpFunctionalExtensions;
using PetFamily.Domain.Shared;

namespace PetFamily.Domain.ValueObjects;

// ФИО волонтёра
public sealed class FullName : ValueObject
{
    private FullName() { }
    
    public string FirstName { get; }
    public string LastName { get; }
    public string? MiddleName { get; }

    public override string ToString() => MiddleName is null
        ? $"{FirstName} {LastName}"
        : $"{FirstName} {LastName} {MiddleName}";

    private FullName(string firstName, string lastName, string? middleName)
    {
        FirstName = firstName;
        LastName = lastName;
        MiddleName = middleName;
    }
    
    public static Result<FullName, Error> Create(string firstName, string lastName, string? middleName)
    {
        var validationResult = Validate(firstName, lastName, middleName);
        if (validationResult.IsFailure)
            return validationResult.Error;

        var trimmedFirstName = firstName.Trim();
        var trimmedLastName = lastName.Trim();
        var trimmedMiddleName = string.IsNullOrWhiteSpace(middleName)
            ? null
            : middleName.Trim();

        return new FullName(trimmedFirstName, trimmedLastName, trimmedMiddleName);
    }
    
    private static UnitResult<Error> Validate(string firstName, string lastName, string? middleName)
    {
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            return Error.Validation("fullname.is.invalid", "Имя и фамилия обязательны");

        if (firstName.Trim().Length > Constants.MaxNameLength ||
            lastName.Trim().Length > Constants.MaxNameLength ||
            middleName?.Trim().Length > Constants.MaxNameLength)
        {
            return Error.Validation("fullname.is.invalid", "ФИО слишком длинное");
        }

        return UnitResult.Success<Error>();
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return FirstName;
        yield return LastName;
        yield return MiddleName?? string.Empty;
    }
}