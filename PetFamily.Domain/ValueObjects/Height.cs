using CSharpFunctionalExtensions;
using PetFamily.Domain.Shared;

namespace PetFamily.Domain.ValueObjects;

public sealed record Height
{
    private Height() { }
    
    public double Value { get; }

    private Height(double value)
    {
        Value = value;
    }
    
    public static Result<Height, Error> Create(double value)
    {
        if(!double.IsInfinity(value) || value > Constants.MaxHeight || value < Constants.MinHeight || double.IsNaN(value))
            return Error.Validation("height.is.invalid", $"Рост должен быть от {Constants.MinHeight} до {Constants.MaxHeight} см");

        return Result.Success<Height, Error>(new Height(value));
    }
}