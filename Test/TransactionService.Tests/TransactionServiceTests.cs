using System.Linq.Expressions;
using TransactionService.Core.Dtos.Request;
using TransactionService.Core.Entities;
using TransactionService.Core.Entities.Enums;
using TransactionService.Repositories.Interfaces;
using Service = TransactionService.Services.Implementations.TransactionService;

namespace TransactionService.Tests;

public class TransactionServiceTests
{
    private readonly FakeRepository _repository = new();
    private readonly Service _service;

    public TransactionServiceTests() => _service = new Service(_repository, _repository);

    private static CreateTransactionRequestModel Expense() => new()
    {
        Amount = 24.50m,
        Type = TransactionType.Expense,
        Category = " Food ",
        Date = new DateOnly(2027, 1, 1),
        Note = "Groceries"
    };

    [Fact]
    public async Task Create_SavesTheTransaction()
    {
        var result = await _service.CreateAsync(Expense());

        Assert.True(result.Status);
        var saved = Assert.Single(_repository.Saved);
        Assert.Equal(24.50m, saved.Amount);
        Assert.Equal("Food", saved.Category);
        Assert.Equal(saved.Id, result.Data!.Id);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("1.234")]
    public async Task Create_RejectsABadAmount(string amount)
    {
        var model = Expense();
        model.Amount = decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture);

        Assert.False((await _service.CreateAsync(model)).Status);
        Assert.Empty(_repository.Saved);
    }

    [Fact]
    public async Task Create_RejectsAMissingTypeDateOrCategory()
    {
        var noType = Expense();
        noType.Type = default;
        var noDate = Expense();
        noDate.Date = default;
        var noCategory = Expense();
        noCategory.Category = " ";

        Assert.Equal("Type must be Income or Expense.", (await _service.CreateAsync(noType)).Message);
        Assert.Equal("Date is required.", (await _service.CreateAsync(noDate)).Message);
        Assert.Equal("Category is required.", (await _service.CreateAsync(noCategory)).Message);
        Assert.Empty(_repository.Saved);
    }

    [Fact]
    public async Task Delete_HidesTheTransactionButKeepsTheRow()
    {
        var id = (await _service.CreateAsync(Expense())).Data!.Id;

        Assert.True((await _service.SoftDeleteAsync(id)).Status);

        Assert.False((await _service.GetAsync(id)).Status);
        Assert.Empty((await _service.GetAll()).Data!);
        Assert.Single(_repository.Saved);
    }

    // Keeps transactions in memory, so these tests check the rules without needing MySQL.
    private sealed class FakeRepository : ITransactionRepository, IUnitOfWork
    {
        private readonly List<Transaction> _pending = [];
        public List<Transaction> Saved { get; } = [];

        public Task CreateAsync(Transaction entity) { _pending.Add(entity); return Task.CompletedTask; }
        public Task<int> SaveChangesAsync()
        {
            var count = _pending.Count;
            Saved.AddRange(_pending);
            _pending.Clear();
            return Task.FromResult(count);
        }
        public Task Update(Transaction entity) => Task.CompletedTask;
        public Task SoftDeleteAsync(Transaction entity) { entity.IsDeleted = true; return Task.CompletedTask; }
        public Task DeleteAsync(Transaction entity) { Saved.Remove(entity); return Task.CompletedTask; }
        public Task<bool> CheckAsync(Expression<Func<Transaction, bool>> predicate) => Task.FromResult(Saved.Any(predicate.Compile()));
        public Task<List<Transaction>> GetAllAsync(Expression<Func<Transaction, bool>> predicate) => Task.FromResult(Saved.Where(predicate.Compile()).ToList());
        public Task<Transaction?> GetByIdAsync(Guid id) => Task.FromResult(Saved.FirstOrDefault(t => t.Id == id && !t.IsDeleted));
        public Task<List<Transaction>> GetAllOrderedAsync() => Task.FromResult(Saved.Where(t => !t.IsDeleted).OrderByDescending(t => t.Date).ToList());
    }
}
