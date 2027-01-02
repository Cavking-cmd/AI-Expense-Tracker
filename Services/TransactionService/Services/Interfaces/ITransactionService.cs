using TransactionService.Core.Dtos;
using TransactionService.Core.Dtos.Request;

namespace TransactionService.Services.Interfaces
{
    public interface ITransactionService
    {
        Task<BaseResponse<TransactionDto>> CreateAsync(CreateTransactionRequestModel model);
        Task<BaseResponse<ICollection<TransactionDto>>> GetAll();
        Task<BaseResponse<TransactionDto>> GetAsync(Guid id);
        Task<BaseResponse<TransactionDto>> UpdateAsync(UpdateTransactionRequestModel model);
        Task<BaseResponse<bool>> SoftDeleteAsync(Guid id);
    }
}
