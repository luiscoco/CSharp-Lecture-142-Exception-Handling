using ExceptionHandlingBestPracticesLab.Exceptions;

namespace ExceptionHandlingBestPracticesLab.Services;

public static class PaymentService
{
    public static void ProcessPayment(string provider, string transactionId)
    {
        try
        {
            SimulateProviderCall(provider, transactionId);
        }
        catch (TimeoutException ex)
        {
            throw new PaymentProcessingException(
                provider,
                transactionId,
                "The payment provider did not respond in time.",
                ex);
        }
    }

    public static void ProcessDemoPayment(string scenario)
    {
        switch (scenario)
        {
            case "declined":
                throw new PaymentDeclinedException("The card issuer declined the payment.");
            case "timeout":
                throw new TimeoutException("The payment provider timed out.");
            case "invalid-state":
                throw new InvalidOperationException("The payment session is already closed.");
            default:
                Console.WriteLine("Payment processed.");
                break;
        }
    }

    private static void SimulateProviderCall(string provider, string transactionId)
    {
        _ = provider;
        _ = transactionId;
        throw new TimeoutException("Simulated provider timeout.");
    }
}
