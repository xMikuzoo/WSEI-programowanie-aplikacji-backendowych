namespace AppCore.Exceptions;

public class GateNotFoundException : Exception
{
    public GateNotFoundException(string message) : base(message) { }
}
