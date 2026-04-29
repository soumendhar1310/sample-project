using System;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using BankingSystem.Core.Models;
using BankingSystem.Core.Repositories;

namespace BankingSystem.Core.Repositories.Tests
{
    [TestFixture]
    public class InMemoryTransactionRepositoryGeneratedTests
    {
        private InMemoryTransactionRepository _repository = null!;

        [SetUp]
        public void SetUp()
        {
            _repository = new InMemoryTransactionRepository();
        }

        [Test]
        public async Task GetByIdAsync_WhenNoTransaction_ReturnsNull()
        {
            var result = await _repository.GetByIdAsync(Guid.NewGuid());
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task CreateAsync_WhenTransactionIsAdded_CanBeRetrievedById()
        {
            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                AccountId = Guid.NewGuid(),
                TransactionDate = DateTime.UtcNow,
                Amount = 100m,
                BalanceAfter = 200m,
                Description = "Test",
                Type = 0
            };

            var created = await _repository.CreateAsync(transaction);
            Assert.That(created, Is.Not.Null);
            Assert.That(created.Id, Is.EqualTo(transaction.Id));

            var fetched = await _repository.GetByIdAsync(transaction.Id);
            Assert.That(fetched, Is.Not.Null);
            Assert.That(fetched?.Id, Is.EqualTo(transaction.Id));
            Assert.That(fetched?.Amount, Is.EqualTo(100m));
            Assert.That(fetched?.Description, Is.EqualTo("Test"));
        }

        [Test]
        public async Task GetByAccountIdAsync_WhenNoTransactions_ReturnsEmpty()
        {
            var result = await _repository.GetByAccountIdAsync(Guid.NewGuid());
            Assert.That(result, Is.EquivalentTo(Array.Empty<Transaction>()));
        }

        [Test]
        public async Task GetByAccountIdAsync_WhenMultipleTransactions_ReturnsAllOrderedDescendingByDate()
        {
            var accountId = Guid.NewGuid();

            var older = new Transaction
            {
                Id = Guid.NewGuid(),
                AccountId = accountId,
                TransactionDate = new DateTime(2023, 1, 1),
                Amount = 50m,
                BalanceAfter = 150m,
                Type = 0
            };

            var newer = new Transaction
            {
                Id = Guid.NewGuid(),
                AccountId = accountId,
                TransactionDate = new DateTime(2023, 6, 1),
                Amount = 100m,
                BalanceAfter = 250m,
                Type = 0
            };

            await _repository.CreateAsync(older);
            await _repository.CreateAsync(newer);

            var results = await _repository.GetByAccountIdAsync(accountId);

            Assert.That(results.Count(), Is.EqualTo(2));
            Assert.That(results.First().TransactionDate, Is.EqualTo(newer.TransactionDate));
            Assert.That(results.Last().TransactionDate, Is.EqualTo(older.TransactionDate));
            Assert.That(results, Does.Contain(newer).And.Contain(older));
        }
    }
}