using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BankingSystem.Core.Enums;
using BankingSystem.Core.Models;
using BankingSystem.Core.Repositories;
using NUnit.Framework;

namespace BankingSystem.Core.Repositories.Tests;

[TestFixture]
public class InMemoryHoldRepositoryGeneratedTests
{
    private InMemoryHoldRepository _repository = null!;

    [SetUp]
    public void SetUp()
    {
        _repository = new InMemoryHoldRepository();
    }

    [Test]
    public async Task CreateAsync_Should_Add_Hold_And_Return_It()
    {
        var hold = new Hold
        {
            Id = Guid.NewGuid(),
            AccountId = Guid.NewGuid(),
            Amount = 100m,
            Reason = "Test",
            Status = HoldStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _repository.CreateAsync(hold);

        Assert.That(result, Is.EqualTo(hold));
        var fetched = await _repository.GetByIdAsync(hold.Id);
        Assert.That(fetched, Is.Not.Null);
        Assert.That(fetched!.Id, Is.EqualTo(hold.Id));
    }

    [Test]
    public async Task GetByIdAsync_Should_Return_Null_If_Not_Found()
    {
        var id = Guid.NewGuid();

        var result = await _repository.GetByIdAsync(id);

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task GetByIdAsync_Should_Return_Correct_Hold()
    {
        var hold = new Hold
        {
            Id = Guid.NewGuid(),
            AccountId = Guid.NewGuid(),
            Amount = 50m,
            Reason = "Hold test",
            Status = HoldStatus.Active,
            CreatedAt = DateTime.UtcNow
        };
        await _repository.CreateAsync(hold);

        var result = await _repository.GetByIdAsync(hold.Id);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Id, Is.EqualTo(hold.Id));
        Assert.That(result.AccountId, Is.EqualTo(hold.AccountId));
    }

    [Test]
    public async Task GetActiveHoldsByAccountIdAsync_Should_Return_Only_Active_Holds_For_Account()
    {
        var accountId = Guid.NewGuid();
        var activeHold1 = new Hold
        {
            Id = Guid.NewGuid(),
            AccountId = accountId,
            Amount = 20m,
            Reason = "Active 1",
            Status = HoldStatus.Active,
            CreatedAt = DateTime.UtcNow.AddMinutes(-1)
        };
        var activeHold2 = new Hold
        {
            Id = Guid.NewGuid(),
            AccountId = accountId,
            Amount = 30m,
            Reason = "Active 2",
            Status = HoldStatus.Active,
            CreatedAt = DateTime.UtcNow
        };
        var releasedHold = new Hold
        {
            Id = Guid.NewGuid(),
            AccountId = accountId,
            Amount = 40m,
            Reason = "Released",
            Status = HoldStatus.Released,
            CreatedAt = DateTime.UtcNow
        };
        var otherAccountHold = new Hold
        {
            Id = Guid.NewGuid(),
            AccountId = Guid.NewGuid(),
            Amount = 50m,
            Reason = "Other account active",
            Status = HoldStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.CreateAsync(activeHold1);
        await _repository.CreateAsync(activeHold2);
        await _repository.CreateAsync(releasedHold);
        await _repository.CreateAsync(otherAccountHold);

        var result = await _repository.GetActiveHoldsByAccountIdAsync(accountId);

        Assert.That(result, Is.EquivalentTo(new[] { activeHold2, activeHold1 }));
        Assert.That(result.First().CreatedAt, Is.GreaterThan(result.Last().CreatedAt));
    }

    [Test]
    public async Task UpdateAsync_Should_Update_Existing_Hold()
    {
        var hold = new Hold
        {
            Id = Guid.NewGuid(),
            AccountId = Guid.NewGuid(),
            Amount = 60m,
            Reason = "Original",
            Status = HoldStatus.Active,
            CreatedAt = DateTime.UtcNow
        };
        await _repository.CreateAsync(hold);

        var updatedHold = new Hold
        {
            Id = hold.Id,
            AccountId = hold.AccountId,
            Amount = 70m,
            Reason = "Updated",
            Status = HoldStatus.Released,
            CreatedAt = hold.CreatedAt,
            ReleasedAt = DateTime.UtcNow
        };

        var result = await _repository.UpdateAsync(updatedHold);

        Assert.That(result, Is.EqualTo(updatedHold));

        var fetched = await _repository.GetByIdAsync(hold.Id);
        Assert.That(fetched, Is.Not.Null);
        Assert.That(fetched!.Amount, Is.EqualTo(70m));
        Assert.That(fetched.Reason, Does.Contain("Updated"));
        Assert.That(fetched.Status, Is.EqualTo(HoldStatus.Released));
        Assert.That(fetched.ReleasedAt, Is.Not.Null);
    }

    [Test]
    public async Task UpdateAsync_Should_Add_Hold_If_Not_Exists()
    {
        var hold = new Hold
        {
            Id = Guid.NewGuid(),
            AccountId = Guid.NewGuid(),
            Amount = 80m,
            Reason = "Not existing",
            Status = HoldStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _repository.UpdateAsync(hold);

        Assert.That(result, Is.EqualTo(hold));

        var fetched = await _repository.GetByIdAsync(hold.Id);
        Assert.That(fetched, Is.Null);
    }
}