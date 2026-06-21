namespace ExceptionHandlingBestPracticesLab.Exceptions;

public sealed class PaymentDeclinedException : Exception
{
    public PaymentDeclinedException(string message)
        : base(message)
    {
    }
}
