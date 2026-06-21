# Exception Handling Best Practices Decision Guide

| Scenario | Recommended approach | Why | Example |
| --- | --- | --- | --- |
| Caller violates a method contract | Throw a specific argument exception | The caller can fix the bug | `throw new ArgumentException("Invalid email.", nameof(email));` |
| User enters invalid text | Try pattern | Invalid input is expected | `int.TryParse(input, out var value)` |
| Business rule fails | Result pattern | Failure is part of normal flow | `Result<User>.Fail("Age must be at least 18.")` |
| Required file is missing | Throw or wrap exception | Infrastructure failure is exceptional | `ConfigurationLoadException` |
| Low-level failure crosses a layer | Wrap and preserve InnerException | Adds useful context | `throw new DataAccessException(message, ex);` |
| Cleanup for IDisposable | `using` | Shorter and less error-prone | `using var stream = File.OpenRead(path);` |
| Conditional handling | Exception filter | Keeps catch blocks focused | `catch (ApiException ex) when (ex.StatusCode == 404)` |
| Multiple async operations | `Task.WhenAll` plus per-task inspection | More than one task may fail | inspect `task.Exception` |
| Cancellation requested | Catch `OperationCanceledException` separately | Cancellation is often expected | do not log as error |
| Last application boundary | Log and return a safe response | Prevents technical details leaking | return a controlled exit code |

## 1. When to throw an exception

Throw when the caller violated a contract, an operation cannot complete, or an infrastructure dependency fails unexpectedly.

## 2. When to catch an exception

Catch when you can recover, retry, translate, add context, log at a boundary, or clean up safely.

## 3. When not to catch an exception

Do not catch when you cannot recover and cannot add useful context. Let the caller or boundary handler handle it.

## 4. When to use finally

Use `finally` for cleanup that must run whether the operation succeeds or fails.

## 5. When to use using

Use `using` for `IDisposable` resources whenever possible. It clearly communicates ownership and lifetime.

## 6. When to use Try pattern

Use Try methods for common expected failures, especially parsing and simple validation.

## 7. When to use Result pattern

Use Result for expected business validation where the caller needs a user-facing error message.

## 8. When to wrap exceptions

Wrap when crossing an architectural boundary and the higher layer needs domain-specific context.

## 9. When to create custom exceptions

Create custom exceptions only when they represent meaningful application failures and add useful data.

## 10. When to use exception filters

Use filters when the same exception type needs different handling based on simple conditions.

## 11. How to handle async exceptions

Await tasks and place try-catch around `await` when the current method can handle the failure.

## 12. How to handle cancellation

Pass `CancellationToken` through the call chain and handle `OperationCanceledException` separately.

## 13. How to log responsibly

Log enough context to diagnose the failure, but avoid secrets and private user data.

## 14. How to avoid common anti-patterns

Avoid empty catches, blanket catch-all blocks, `throw ex;`, fake success, throwing from `finally`, and exceptions for normal validation.
