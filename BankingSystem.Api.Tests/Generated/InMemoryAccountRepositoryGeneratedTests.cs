using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BankingSystem.Core.Models;
using BankingSystem.Core.Repositories;
using NUnit.Framework;

namespace BankingSystem.Core.Repositories.Tests;

[TestFixture]
public class InMemoryAccountRepositoryGeneratedTests
{
    private InMemoryAccountRepository _repository = null!;

    [SetUp]
    public void SetUp()
    {
        _repository = new InMemoryAccountRepository();
    }

    [Test]
    public async Task CreateAsync_Should_AddAccount()
    {
        var account = new Account
        {
            Id = Guid.NewGuid(),
            AccountNumber = "12345"
        };

        var created = await _repository.CreateAsync(account);

        Assert.That(created, Is.EqualTo(account));
        var fromRepo = await _repository.GetByIdAsync(account.Id);
        Assert.That(fromRepo, Is.Not.Null);
        Assert.That(fromRepo!.Id, Is.EqualTo(account.Id));
    }

    [Test]
    public async Task GetByIdAsync_Should_ReturnNull_When_NotFound()
    {
        var result = await _repository.GetByIdAsync(Guid.NewGuid());
        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task GetByAccountNumberAsync_Should_ReturnNull_When_NotFound()
    {
        var result = await _repository.GetByAccountNumberAsync("nonexistent");
        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task GetAllAsync_Should_ReturnAllCreatedAccounts()
    {
        var account1 = new Account { Id = Guid.NewGuid(), AccountNumber = "A1" };
        var account2 = new Account { Id = Guid.NewGuid(), AccountNumber = "A2" };
        await _repository.CreateAsync(account1);
        await _repository.CreateAsync(account2);

        var all = await _repository.GetAllAsync();

        Assert.That(all, Is.EquivalentTo(new[] { account1, account2 }));
    }

    [Test]
    public async Task UpdateAsync_Should_ReplaceExistingAccount()
    {
        var account = new Account { Id = Guid.NewGuid(), AccountNumber = "U1" };
        await _repository.CreateAsync(account);

        var updated = new Account
        {
            Id = account.Id,
            AccountNumber = "U1-Updated"
        };

        var result = await _repository.UpdateAsync(updated);

        Assert.That(result.AccountNumber, Is.EqualTo("U1-Updated"));
        var fromRepo = await _repository.GetByIdAsync(account.Id);
        Assert.That(fromRepo, Is.Not.Null);
        Assert.That(fromRepo!.AccountNumber, Is.EqualTo("U1-Updated"));
    }

    [Test]
    public async Task UpdateAsync_Should_ReturnAccountEvenIfNotExists()
    {
        var account = new Account { Id = Guid.NewGuid(), AccountNumber = "NonExist" };
        var result = await _repository.UpdateAsync(account);
        Assert.That(result, Is.EqualTo(account));
        var fromRepo = await _repository.GetByIdAsync(account.Id);
        Assert.That(fromRepo, Is.Null);
    }

    [Test]
    public async Task DeleteAsync_Should_Remove_AndReturnTrue_WhenAccountExists()
    {
        var account = new Account { Id = Guid.NewGuid(), AccountNumber = "Del1" };
        await _repository.CreateAsync(account);

        var deleted = await _repository.DeleteAsync(account.Id);

        Assert.That(deleted, Is.True);
        var fromRepo = await _repository.GetByIdAsync(account.Id);
        Assert.That(fromRepo, Is.Null);
    }

    [Test]
    public async Task DeleteAsync_Should_ReturnFalse_WhenAccountDoesNotExist()
    {
        var deleted = await _repository.DeleteAsync(Guid.NewGuid());
        Assert.That(deleted, Is.False);
    }
}