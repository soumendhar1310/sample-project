using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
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
    public async Task GetByIdAsync_ReturnsNull_WhenAccountNotFound()
    {
        var result = await _repository.GetByIdAsync(Guid.NewGuid());
        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task CreateAsync_AddsAccount_And_GetByIdAsync_ReturnsAccount()
    {
        var account = new Account { Id = Guid.NewGuid(), AccountNumber = "ACC123" };
        var created = await _repository.CreateAsync(account);
        Assert.That(created, Is.Not.Null);
        Assert.That(created.Id, Is.EqualTo(account.Id));

        var fetched = await _repository.GetByIdAsync(account.Id);
        Assert.That(fetched, Is.Not.Null);
        Assert.That(fetched!.Id, Is.EqualTo(account.Id));
        Assert.That(fetched.AccountNumber, Is.EqualTo(account.AccountNumber));
    }

    [Test]
    public async Task GetByAccountNumberAsync_ReturnsAccount_WhenExists()
    {
        var account = new Account { Id = Guid.NewGuid(), AccountNumber = "ACC456" };
        await _repository.CreateAsync(account);

        var fetched = await _repository.GetByAccountNumberAsync(account.AccountNumber);
        Assert.That(fetched, Is.Not.Null);
        Assert.That(fetched!.AccountNumber, Is.EqualTo(account.AccountNumber));
    }

    [Test]
    public async Task GetByAccountNumberAsync_ReturnsNull_WhenDoesNotExist()
    {
        var fetched = await _repository.GetByAccountNumberAsync("NON_EXISTENT");
        Assert.That(fetched, Is.Null);
    }

    [Test]
    public async Task GetAllAsync_ReturnsAllCreatedAccounts()
    {
        var account1 = new Account { Id = Guid.NewGuid(), AccountNumber = "ACC1" };
        var account2 = new Account { Id = Guid.NewGuid(), AccountNumber = "ACC2" };
        await _repository.CreateAsync(account1);
        await _repository.CreateAsync(account2);

        var all = await _repository.GetAllAsync();
        Assert.That(all, Is.EquivalentTo(new[] { account1, account2 }));
    }

    [Test]
    public async Task UpdateAsync_ReplacesExistingAccount()
    {
        var account = new Account { Id = Guid.NewGuid(), AccountNumber = "UPD1", AccountHolderName = "Initial" };
        await _repository.CreateAsync(account);

        var updatedAccount = new Account
        {
            Id = account.Id,
            AccountNumber = "UPD1",
            AccountHolderName = "Updated"
        };

        var result = await _repository.UpdateAsync(updatedAccount);
        Assert.That(result.AccountHolderName, Is.EqualTo("Updated"));

        var fetched = await _repository.GetByIdAsync(account.Id);
        Assert.That(fetched, Is.Not.Null);
        Assert.That(fetched!.AccountHolderName, Is.EqualTo("Updated"));
    }

    [Test]
    public async Task DeleteAsync_RemovesAccountAndReturnsTrue()
    {
        var account = new Account { Id = Guid.NewGuid(), AccountNumber = "DEL1" };
        await _repository.CreateAsync(account);

        var deleteResult = await _repository.DeleteAsync(account.Id);
        Assert.That(deleteResult, Is.True);

        var fetched = await _repository.GetByIdAsync(account.Id);
        Assert.That(fetched, Is.Null);
    }

    [Test]
    public async Task DeleteAsync_ReturnsFalse_WhenAccountDoesNotExist()
    {
        var result = await _repository.DeleteAsync(Guid.NewGuid());
        Assert.That(result, Is.False);
    }
}