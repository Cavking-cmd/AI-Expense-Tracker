using TransactionService.Core.Entities.Enums;

namespace TransactionService.Core.Dtos.Request
{
    public class TransactionDto
    {
        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public TransactionType Type { get; set; }
        public required string Category { get; set; }
        public DateOnly Date { get; set; }
        public string? Note { get; set; }
    }

    public class CreateTransactionRequestModel
    {
        public decimal Amount { get; set; }
        public TransactionType Type { get; set; }
        public required string Category { get; set; }
        public DateOnly Date { get; set; }
        public string? Note { get; set; }
    }

    public class UpdateTransactionRequestModel : CreateTransactionRequestModel
    {
        public required Guid Id { get; set; }
    }
}
