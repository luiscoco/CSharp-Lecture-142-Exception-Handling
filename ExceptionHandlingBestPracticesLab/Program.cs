using ExceptionHandlingBestPracticesLab.Demos;
using ExceptionHandlingBestPracticesLab.Exercises;

while (true)
{
    Console.WriteLine();
    Console.WriteLine("Exception Handling Best Practices Lab");
    Console.WriteLine("1. Catch Specific Exceptions Demo");
    Console.WriteLine("2. Avoid Catch-All Best Practice Demo");
    Console.WriteLine("3. Empty Catch Block Anti-Pattern Demo");
    Console.WriteLine("4. Correct Rethrow Demo");
    Console.WriteLine("5. Exception Wrapping Best Practice Demo");
    Console.WriteLine("6. Exception Filters Best Practice Demo");
    Console.WriteLine("7. Guard Clauses Demo");
    Console.WriteLine("8. Avoid Exceptions for Validation Demo");
    Console.WriteLine("9. Result Pattern Demo");
    Console.WriteLine("10. Exceptions vs Result Decision Demo");
    Console.WriteLine("11. Logging Without Swallowing Demo");
    Console.WriteLine("12. Finally Anti-Pattern Demo");
    Console.WriteLine("13. using Instead of finally Demo");
    Console.WriteLine("14. Restore State on Failure Demo");
    Console.WriteLine("15. Custom Exceptions That Add Value Demo");
    Console.WriteLine("16. Async Exception Handling Best Practices Demo");
    Console.WriteLine("17. Task.WhenAll Exception Handling Demo");
    Console.WriteLine("18. Cancellation Handling Best Practice Demo");
    Console.WriteLine("19. Layered Exception Handling Best Practice Demo");
    Console.WriteLine("20. Global Boundary Handling Demo");
    Console.WriteLine("21. Exception Handling Anti-Patterns Demo");
    Console.WriteLine("22. Exception Documentation Demo");
    Console.WriteLine("23. Student Challenges");
    Console.WriteLine("24. Student Challenge Solutions");
    Console.WriteLine("0. Exit");
    Console.Write("Choose an option: ");

    var choice = Console.ReadLine();
    Console.WriteLine();

    switch (choice)
    {
        case "1":
            CatchSpecificExceptionsDemo.Run();
            break;
        case "2":
            AvoidCatchAllBestPracticeDemo.Run();
            break;
        case "3":
            EmptyCatchBlockAntiPatternDemo.Run();
            break;
        case "4":
            CorrectRethrowDemo.Run();
            break;
        case "5":
            ExceptionWrappingBestPracticeDemo.Run();
            break;
        case "6":
            ExceptionFiltersBestPracticeDemo.Run();
            break;
        case "7":
            GuardClausesDemo.Run();
            break;
        case "8":
            AvoidExceptionsForValidationDemo.Run();
            break;
        case "9":
            ResultPatternDemo.Run();
            break;
        case "10":
            ExceptionsVsResultDecisionDemo.Run();
            break;
        case "11":
            LoggingWithoutSwallowingDemo.Run();
            break;
        case "12":
            FinallyAntiPatternDemo.Run();
            break;
        case "13":
            UsingInsteadOfFinallyDemo.Run();
            break;
        case "14":
            RestoreStateOnFailureDemo.Run();
            break;
        case "15":
            CustomExceptionsThatAddValueDemo.Run();
            break;
        case "16":
            await AsyncExceptionHandlingBestPracticesDemo.RunAsync();
            break;
        case "17":
            await TaskWhenAllExceptionHandlingDemo.RunAsync();
            break;
        case "18":
            await CancellationHandlingBestPracticeDemo.RunAsync();
            break;
        case "19":
            LayeredExceptionHandlingBestPracticeDemo.Run();
            break;
        case "20":
            GlobalBoundaryHandlingDemo.Run();
            break;
        case "21":
            ExceptionHandlingAntiPatternsDemo.Run();
            break;
        case "22":
            new ExceptionDocumentationDemo().Run();
            break;
        case "23":
            ExceptionBestPracticesStudentChallenges.Run();
            break;
        case "24":
            ExceptionBestPracticesStudentChallenges.ShowSolutions();
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Unknown option.");
            break;
    }
}
