using CSharpFunctionalExtensions;
using PetFamily.Domain.Shared;

namespace PetFamily.Domain.ValueObjects;

public sealed record Color
{
    private Color()
    {
    }

    private Color(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public override string ToString() => Value;

    public static Result<Color, Error> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return Error.Validation("color.is.required", "Окрас питомца обязателен");

        var trimmed = value.Trim();
        if (trimmed.Length > Constants.MaxColorLength)
            return Error.Validation("color.is.invalid", $"Окрас не должен превышать {Constants.MaxColorLength} символов");

        return new Color(trimmed);
    }
}