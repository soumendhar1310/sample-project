using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BankingSystem.Core.Models;
using BankingSystem.Core.Repositories;
using NUnit.Framework;

namespace BankingSystem.Core.Repositories.Tests;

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
    public async Task GetByIdAsync_ReturnsNull_WhenTransactionDoesNotExist()
    {
        var result = await _repository.GetByIdAsync(Guid.NewGuid());
        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task CreateAsync_AddsTransaction_AndCanRetrieveById()
    {
        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            AccountId = Guid.NewGuid(),
            Amount = 100.0m,
            BalanceAfter = 1000.0m,
            Description = "Test transaction",
            TransactionDate = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            Type = 0
        };

        var created = await _repository.CreateAsync(transaction);
        Assert.That(created, Is.Not.Null);
        Assert.That(created.Id, Is.EqualTo(transaction.Id));

        var retrieved = await _repository.GetByIdAsync(transaction.Id);
        Assert.That(retrieved, Is.Not.Null);
        Assert.That(retrieved?.Id, Is.EqualTo(transaction.Id));
    }

    [Test]
    public async Task GetByAccountIdAsync_ReturnsTransactionsForAccount_OrderedByDateDescending()
    {
        var accountId = Guid.NewGuid();

        var tx1 = new Transaction
        {
            Id = Guid.NewGuid(),
            AccountId = accountId,
            TransactionDate = new DateTime(2020, 1, 1),
            Amount = 50,
            BalanceAfter = 150,
            Type = 0,
            Description = "Old transaction",
            CreatedAt = DateTime.UtcNow
        };

        var tx2 = new Transaction
        {
            Id = Guid.NewGuid(),
            AccountId = accountId,
            TransactionDate = new DateTime(2021, 1, 1),
            Amount = 100,
            BalanceAfter = 250,
            Type = 0,
            Description = "Newer transaction",
            CreatedAt = DateTime.UtcNow
        };

        await _repository.CreateAsync(tx1);
        await _repository.CreateAsync(tx2);

        var transactions = (await _repository.GetByAccountIdAsync(accountId)).ToList();

        Assert.That(transactions.Count, Is.EqualTo(2));
        Assert.That(transactions[0].TransactionDate, Is.GreaterThanOrEqualTo(transactions[1].TransactionDate));
        Assert.That(transactions.Select(t => t.Id), Is.EquivalentTo(new[] { tx1.Id, tx2.Id }));
    }

    [Test]
    public async Task GetByAccountIdAsync_ReturnsEmpty_WhenNoTransactionsForAccount()
    {
        var result = await _repository.GetByAccountIdAsync(Guid.NewGuid());
        Assert.That(result, Is.Not.Null);
        Assert.That(result, Is.Empty);
    }
}