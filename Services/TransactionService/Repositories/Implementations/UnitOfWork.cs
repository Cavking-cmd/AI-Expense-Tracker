using TransactionService.DataContext;
using TransactionService.Repositories.Interfaces;

namespace TransactionService.Repositories.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TransactionDbContext _context;
        public UnitOfWork(TransactionDbContext context)
        {
            _context = context;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
