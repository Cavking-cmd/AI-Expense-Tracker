namespace TransactionService.Core.Entities.Enums
{
    // Starts at 1 so that a request with no type is rejected instead of being saved as Income.
    public enum TransactionType
    {
        Income = 1,
        Expense = 2
    }
}
