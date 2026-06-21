# Exception Handling Standards Guide

## 1. Catch only what you can handle

Catch an exception only when the code can recover, add useful context, translate it at a boundary, or log it before rethrowing.

Bad:

```csharp
try { SaveOrder(order); }
catch (Exception) { }
```

Good:

```csharp
try { SaveOrder(order); }
catch (TimeoutException ex)
{
    logger.LogError(ex, "Order save timed out.");
    throw;
}
```

## 2. Use specific exception types

Specific catch blocks make recovery clearer.

```csharp
catch (FormatException) { Console.WriteLine("The value is not a number."); }
catch (DivideByZeroException) { Console.WriteLine("The denominator cannot be zero."); }
```

## 3. Avoid empty catch blocks

If ignoring an exception is intentional, document why.

```csharp
catch (FileNotFoundException)
{
    // Safe to ignore: the goal is to ensure the temp file does not exist.
}
```

## 4. Preserve stack traces with throw;

Use `throw;` inside a catch block.

Bad:

```csharp
catch (Exception ex) { throw ex; }
```

Good:

```csharp
catch (Exception) { throw; }
```

## 5. Preserve InnerException when wrapping

```csharp
catch (IOException ex)
{
    throw new DataAccessException("Could not load report data.", ex);
}
```

## 6. Do not use exceptions for common validation flow

Invalid user input is expected. Prefer `TryParse` or a result type.

## 7. Use Try or Result patterns for expected failures

Use `TryParse` for simple parsing and `Result<T>` for business validation that returns user-facing errors.

## 8. Use using for IDisposable cleanup

```csharp
using var session = new FakeFileSession("orders.txt");
session.Write("order data");
```

## 9. Treat cancellation separately

Catch `OperationCanceledException` separately. Expected cancellation is not an error.

## 10. Log responsibly

Log useful context, avoid sensitive data, and do not swallow failures just because they were logged.

## 11. Do not expose technical exception details to users

Application boundaries should log technical details and show safe messages.

## 12. Document public API exceptions

Document exceptions that callers can reasonably prevent or handle.
