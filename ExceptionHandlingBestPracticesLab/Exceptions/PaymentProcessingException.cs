namespace ExceptionHandlingBestPracticesLab.Exceptions;

public sealed class PaymentProcessingException : Exception
{
    public PaymentProcessingException(string provider, string transactionId, string message, Exception innerException)
        : base(message, innerException)
    {
        Provider = provider;
        TransactionId = transactionId;
    }

    public string Provider { get; }

    public string TransactionId { get; }
}
