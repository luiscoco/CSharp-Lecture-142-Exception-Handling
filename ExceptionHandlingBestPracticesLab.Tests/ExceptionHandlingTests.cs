using ExceptionHandlingBestPracticesLab.Demos;
using ExceptionHandlingBestPracticesLab.Exceptions;
using ExceptionHandlingBestPracticesLab.Models;
using ExceptionHandlingBestPracticesLab.Services;

namespace ExceptionHandlingBestPracticesLab.Tests;

[TestClass]
public sealed class ExceptionHandlingTests
{
    [TestMethod]
    public void ReadAndDivide_ReturnsExpectedValue()
    {
        // Arrange, Act
        var result = CatchSpecificExceptionsDemo.ReadAndDivide("100", 2);

        // Assert
        Assert.AreEqual(50, result);
    }

    [TestMethod]
    public void ReadAndDivide_ThrowsFormatException_ForInvalidInput()
    {
        // Arrange, Act, Assert
        Assert.ThrowsExactly<FormatException>(() => CatchSpecificExceptionsDemo.ReadAndDivide("abc", 2));
    }

    [TestMethod]
    public void ReadAndDivide_ThrowsDivideByZeroException_ForZeroDenominator()
    {
        // Arrange, Act, Assert
        Assert.ThrowsExactly<DivideByZeroException>(() => CatchSpecificExceptionsDemo.ReadAndDivide("100", 0));
    }

    [TestMethod]
    public void RegisterUser_ThrowsArgumentException_ForInvalidEmail()
    {
        // Arrange
        var service = new UserRegistrationService();

        // Act, Assert
        Assert.ThrowsExactly<ArgumentException>(() => service.Register("invalid-email", 20));
    }

    [TestMethod]
    public void RegisterUser_ThrowsArgumentOutOfRangeException_ForInvalidAge()
    {
        // Arrange
        var service = new UserRegistrationService();

        // Act, Assert
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => service.Register("student@example.com", 17));
    }

    [TestMethod]
    public void TryParseProductId_ReturnsTrue_ForValidInput()
    {
        // Arrange, Act
        var success = ProductIdParser.TryParseProductId("123", out var productId);

        // Assert
        Assert.IsTrue(success);
        Assert.AreEqual(123, productId);
    }

    [TestMethod]
    public void TryParseProductId_ReturnsFalse_ForInvalidInput()
    {
        // Arrange, Act
        var success = ProductIdParser.TryParseProductId("abc", out var productId);

        // Assert
        Assert.IsFalse(success);
        Assert.AreEqual(0, productId);
    }

    [TestMethod]
    public void ResultPattern_ReturnsFailure_ForInvalidBusinessInput()
    {
        // Arrange, Act
        var result = ResultRegistrationService.RegisterUser("", 20);

        // Assert
        Assert.IsFalse(result.Success);
        Assert.IsNull(result.Value);
        Assert.IsNotNull(result.Error);
    }

    [TestMethod]
    public void ResultPattern_ReturnsSuccess_ForValidInput()
    {
        // Arrange, Act
        var result = ResultRegistrationService.RegisterUser("student@example.com", 20);

        // Assert
        Assert.IsTrue(result.Success);
        Assert.AreEqual("student@example.com", result.Value!.Email);
    }

    [TestMethod]
    public void ConfigurationLoadException_PreservesInnerException()
    {
        // Arrange, Act
        var ex = Assert.ThrowsExactly<ConfigurationLoadException>(
            () => ConfigurationService.LoadApplicationConfiguration("missing-settings.json"));

        // Assert
        Assert.IsInstanceOfType<FileNotFoundException>(ex.InnerException);
    }

    [TestMethod]
    public void PaymentProcessingException_StoresProviderAndTransactionId()
    {
        // Arrange, Act
        var ex = Assert.ThrowsExactly<PaymentProcessingException>(
            () => PaymentService.ProcessPayment("DemoPay", "txn-42"));

        // Assert
        Assert.AreEqual("DemoPay", ex.Provider);
        Assert.AreEqual("txn-42", ex.TransactionId);
        Assert.IsInstanceOfType<TimeoutException>(ex.InnerException);
    }

    [TestMethod]
    public async Task OperationCanceledException_IsHandledSeparately()
    {
        // Arrange
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        // Act
        var result = await AsyncDemoService.RunAndReportCancellationAsync(cts.Token);

        // Assert
        Assert.AreEqual("Canceled", result);
    }

    [TestMethod]
    public async Task TaskWhenAllDemo_DetectsFailedTasks()
    {
        // Arrange, Act
        var failures = await AsyncDemoService.GetWhenAllFailuresAsync();

        // Assert
        Assert.HasCount(2, failures);
        Assert.IsTrue(failures.Any(static ex => ex is TimeoutException));
        Assert.IsTrue(failures.Any(static ex => ex is InvalidOperationException));
    }

    [TestMethod]
    public void BankAccountTransfer_PreservesConsistentState_OnFailure()
    {
        // Arrange
        var source = new BankAccount(100);
        var target = new BankAccount(25);

        // Act
        Assert.ThrowsExactly<InvalidOperationException>(
            () => source.TransferToSafely(target, 10, simulateFailure: true));

        // Assert
        Assert.AreEqual(100, source.Balance);
        Assert.AreEqual(25, target.Balance);
    }

    [TestMethod]
    public void LayeredExceptionWrapping_PreservesInnerException()
    {
        // Arrange
        var service = new ReportService();

        // Act
        var ex = Assert.ThrowsExactly<DataAccessException>(() => service.GetReport());

        // Assert
        Assert.IsInstanceOfType<IOException>(ex.InnerException);
    }
}
