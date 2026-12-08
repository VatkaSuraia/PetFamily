using CSharpFunctionalExtensions;
using PetFamily.Domain.Shared;

namespace PetFamily.Domain.ValueObjects;

public sealed record Weight
{
    private Weight() { }
    
    public double Value { get; }

    private Weight(double value)
    {
        Value = value;
    }
    
    public static Result<Weight, Error> Create(double value)
    {
        if(!double.IsInfinity(value) || value > Constants.MaxWeight || value < Constants.MinWeight || double.IsNaN(value))
            return Error.Validation("weight.is.invalid", $"Вес должен быть от {Constants.MinWeight} до {Constants.MaxWeight} кг");

        return Result.Success<Weight, Error>(new Weight(value));
    }
}