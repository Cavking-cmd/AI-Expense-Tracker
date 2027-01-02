using TransactionService.Core.Entities.Enums;

namespace TransactionService.Core.Entities
{
    public class Transaction : BaseEntity
    {
        /// <summary>Always more than zero. Type says whether the money came in or went out.</summary>
        public decimal Amount { get; set; }
        public TransactionType Type { get; set; }
        public required string Category { get; set; }

        /// <summary>The day the money moved, which can be earlier than CreatedDate.</summary>
        public DateOnly Date { get; set; }
        public string? Note { get; set; }
    }
}
