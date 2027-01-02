using Microsoft.EntityFrameworkCore;
using TransactionService.Core.Entities;
using TransactionService.DataContext;
using TransactionService.Repositories.Interfaces;

namespace TransactionService.Repositories.Implementations
{
    public class TransactionRepository : BaseRepository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(TransactionDbContext context) : base(context)
        {
        }

        public Task<List<Transaction>> GetAllOrderedAsync()
        {
            return _context.Transactions
                .AsNoTracking()
                .Where(t => !t.IsDeleted)
                .OrderByDescending(t => t.Date)
                .ThenByDescending(t => t.CreatedDate)
                .ToListAsync();
        }
    }
}
