namespace Contoso.PaymentsApi;

public static class CurrencyCodes
{
    private static readonly HashSet<string> Known =
        new(StringComparer.Ordinal) { "USD", "EUR", "GBP", "CAD", "CHF" };

    public static bool IsKnown(string? code) =>
        code is not null && Known.Contains(code);
}
