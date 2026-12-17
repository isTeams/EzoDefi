namespace Calculator.Core.Domain;

public sealed class ExceptionCalculatrice : Exception
{
    public ExceptionCalculatrice(string message)
        : base(message)
    {
    }
}