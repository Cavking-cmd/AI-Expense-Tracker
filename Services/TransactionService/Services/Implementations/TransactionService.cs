using TransactionService.Core.Dtos;
using TransactionService.Core.Dtos.Request;
using TransactionService.Core.Entities;
using TransactionService.Repositories.Interfaces;
using TransactionService.Services.Interfaces;

namespace TransactionService.Services.Implementations
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public TransactionService(ITransactionRepository transactionRepository, IUnitOfWork unitOfWork)
        {
            _transactionRepository = transactionRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseResponse<TransactionDto>> CreateAsync(CreateTransactionRequestModel model)
        {
            var error = Validate(model);
            if (error != null)
            {
                return new BaseResponse<TransactionDto> { Message = error, Status = false, Data = null };
            }

            var transaction = new Transaction
            {
                Amount = model.Amount,
                Type = model.Type,
                Category = model.Category.Trim(),
                Date = model.Date,
                Note = model.Note?.Trim()
            };

            await _transactionRepository.CreateAsync(transaction);
            await _unitOfWork.SaveChangesAsync();

            return new BaseResponse<TransactionDto> { Message = "Transaction created successfully.", Status = true, Data = ToDto(transaction) };
        }

        public async Task<BaseResponse<ICollection<TransactionDto>>> GetAll()
        {
            var transactions = await _transactionRepository.GetAllOrderedAsync();
            return new BaseResponse<ICollection<TransactionDto>> { Message = "Transactions found.", Status = true, Data = transactions.Select(ToDto).ToList() };
        }

        public async Task<BaseResponse<TransactionDto>> GetAsync(Guid id)
        {
            var transaction = await _transactionRepository.GetByIdAsync(id);
            if (transaction == null)
            {
                return new BaseResponse<TransactionDto> { Message = "Transaction not found.", Status = false, Data = null };
            }

            return new BaseResponse<TransactionDto> { Message = "Transaction found.", Status = true, Data = ToDto(transaction) };
        }

        public async Task<BaseResponse<TransactionDto>> UpdateAsync(UpdateTransactionRequestModel model)
        {
            var error = Validate(model);
            if (error != null)
            {
                return new BaseResponse<TransactionDto> { Message = error, Status = false, Data = null };
            }

            var transaction = await _transactionRepository.GetByIdAsync(model.Id);
            if (transaction == null)
            {
                return new BaseResponse<TransactionDto> { Message = "Transaction not found.", Status = false, Data = null };
            }

            transaction.Amount = model.Amount;
            transaction.Type = model.Type;
            transaction.Category = model.Category.Trim();
            transaction.Date = model.Date;
            transaction.Note = model.Note?.Trim();
            transaction.UpdatedDate = DateTime.UtcNow;

            await _transactionRepository.Update(transaction);

            return new BaseResponse<TransactionDto> { Message = "Transaction updated successfully.", Status = true, Data = ToDto(transaction) };
        }

        public async Task<BaseResponse<bool>> SoftDeleteAsync(Guid id)
        {
            var transaction = await _transactionRepository.GetByIdAsync(id);
            if (transaction == null)
            {
                return new BaseResponse<bool> { Message = "Transaction not found.", Status = false, Data = false };
            }

            await _transactionRepository.SoftDeleteAsync(transaction);

            return new BaseResponse<bool> { Message = "Transaction deleted successfully.", Status = true, Data = true };
        }

        /// <summary>Returns what is wrong with the request, or null when it is fine.</summary>
        private static string? Validate(CreateTransactionRequestModel model)
        {
            if (Validator.CheckNegativeOrZero(model.Amount)) return "Amount must be more than zero.";
            if (Validator.CheckTooManyDecimals(model.Amount)) return "Amount can have at most two decimal places.";
            if (!Enum.IsDefined(model.Type)) return "Type must be Income or Expense.";
            if (Validator.CheckString(model.Category)) return "Category is required.";
            if (Validator.CheckTooLong(model.Category, 50)) return "Category can be at most 50 characters.";
            if (model.Date == default) return "Date is required.";
            if (Validator.CheckTooLong(model.Note, 500)) return "Note can be at most 500 characters.";
            return null;
        }

        private static TransactionDto ToDto(Transaction t) => new TransactionDto
        {
            Id = t.Id,
            Amount = t.Amount,
            Type = t.Type,
            Category = t.Category,
            Date = t.Date,
            Note = t.Note
        };
    }
}
