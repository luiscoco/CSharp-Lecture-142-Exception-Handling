namespace ExceptionHandlingBestPracticesLab.Services;

public static class ProductIdParser
{
    public static int ParseProductIdWithException(string input)
    {
        var productId = int.Parse(input);

        if (productId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(input), "Product id must be positive.");
        }

        return productId;
    }

    public static bool TryParseProductId(string? input, out int productId)
    {
        // Expected invalid user input should use a Try-style API instead of exception control flow.
        if (int.TryParse(input, out productId) && productId > 0)
        {
            return true;
        }

        productId = 0;
        return false;
    }
}
