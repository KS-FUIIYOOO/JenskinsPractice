public static class InvoiceRules
{
    public static bool IsValidAmount(decimal amount) => amount >= 0;
}