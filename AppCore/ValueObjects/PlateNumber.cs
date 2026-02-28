using AppCore.Exceptions;

namespace AppCore.ValueObjects;

public class PlateNumber
{
    public string Value { get; private set; }
    private PlateNumber(string value)
    {
        Value = value;
    }

    public static PlateNumber Of(string value)
    {
        if (value.Length != 8)
        {
            throw new InvalidPlateNumberException("Niepoprawna długość numeru rejestracyjnego.");
        }

        return new PlateNumber(value);
    }
}