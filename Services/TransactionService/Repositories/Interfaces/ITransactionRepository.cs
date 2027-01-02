using TransactionService.Core.Entities;

namespace TransactionService.Repositories.Interfaces
{
    public interface ITransactionRepository : IBaseRepository<Transaction>
    {
        /// <summary>Everything that is not deleted, newest first.</summary>
        Task<List<Transaction>> GetAllOrderedAsync();
    }
}
