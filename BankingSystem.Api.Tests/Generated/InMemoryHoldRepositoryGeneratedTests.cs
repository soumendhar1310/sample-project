using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using BankingSystem.Core.Enums;
using BankingSystem.Core.Models;
using BankingSystem.Core.Repositories;
using NUnit.Framework;

namespace BankingSystem.Core.Repositories.Tests
{
    [TestFixture]
    public class InMemoryHoldRepositoryGeneratedTests
    {
        private InMemoryHoldRepository _repository = null!;

        [SetUp]
        public void Setup()
        {
            _repository = new InMemoryHoldRepository();
        }

        [Test]
        public async Task CreateAsync_ShouldAddHold()
        {
            var hold = new Hold
            {
                Id = Guid.NewGuid(),
                AccountId = Guid.NewGuid(),
                Amount = 100m,
                Reason = "Test hold",
                Status = HoldStatus.Active,
                CreatedAt = DateTime.UtcNow
            };

            var created = await _repository.CreateAsync(hold);

            Assert.That(created, Is.EqualTo(hold));
            var retrieved = await _repository.GetByIdAsync(hold.Id);
            Assert.That(retrieved, Is.Not.Null);
            Assert.That(retrieved!.Id, Is.EqualTo(hold.Id));
        }

        [Test]
        public async Task GetByIdAsync_ShouldReturnNull_WhenNotFound()
        {
            var id = Guid.NewGuid();
            var hold = await _repository.GetByIdAsync(id);
            Assert.That(hold, Is.Null);
        }

        [Test]
        public async Task GetByIdAsync_ShouldReturnHold_WhenFound()
        {
            var hold = new Hold
            {
                Id = Guid.NewGuid(),
                AccountId = Guid.NewGuid(),
                Amount = 50m,
                Reason = "Existing hold",
                Status = HoldStatus.Active,
                CreatedAt = DateTime.UtcNow
            };
            await _repository.CreateAsync(hold);

            var result = await _repository.GetByIdAsync(hold.Id);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Id, Is.EqualTo(hold.Id));
        }

        [Test]
        public async Task GetActiveHoldsByAccountIdAsync_ShouldReturnOnlyActiveHoldsForAccount()
        {
            var accountId = Guid.NewGuid();

            var activeHold1 = new Hold
            {
                Id = Guid.NewGuid(),
                AccountId = accountId,
                Amount = 10m,
                Reason = "Hold 1",
                Status = HoldStatus.Active,
                CreatedAt = DateTime.UtcNow.AddMinutes(-2)
            };
            var activeHold2 = new Hold
            {
                Id = Guid.NewGuid(),
                AccountId = accountId,
                Amount = 20m,
                Reason = "Hold 2",
                Status = HoldStatus.Active,
                CreatedAt = DateTime.UtcNow.AddMinutes(-1)
            };
            var releasedHold = new Hold
            {
                Id = Guid.NewGuid(),
                AccountId = accountId,
                Amount = 30m,
                Reason = "Hold 3",
                Status = HoldStatus.Released,
                CreatedAt = DateTime.UtcNow
            };
            var otherAccountHold = new Hold
            {
                Id = Guid.NewGuid(),
                AccountId = Guid.NewGuid(),
                Amount = 40m,
                Reason = "Other account hold",
                Status = HoldStatus.Active,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.CreateAsync(activeHold1);
            await _repository.CreateAsync(activeHold2);
            await _repository.CreateAsync(releasedHold);
            await _repository.CreateAsync(otherAccountHold);

            var results = await _repository.GetActiveHoldsByAccountIdAsync(accountId);

            Assert.That(results, Is.EquivalentTo(new[] { activeHold2, activeHold1 }));
            Assert.That(results.First(), Is.EqualTo(activeHold2));
            Assert.That(results.Skip(1).First(), Is.EqualTo(activeHold1));
        }

        [Test]
        public async Task UpdateAsync_ShouldReplaceExistingHold()
        {
            var hold = new Hold
            {
                Id = Guid.NewGuid(),
                AccountId = Guid.NewGuid(),
                Amount = 100m,
                Reason = "Initial",
                Status = HoldStatus.Active,
                CreatedAt = DateTime.UtcNow,
            };
            await _repository.CreateAsync(hold);

            var updatedHold = new Hold
            {
                Id = hold.Id,
                AccountId = hold.AccountId,
                Amount = 150m,
                Reason = "Updated",
                Status = HoldStatus.Released,
                CreatedAt = hold.CreatedAt,
                ReleasedAt = DateTime.UtcNow
            };

            var result = await _repository.UpdateAsync(updatedHold);

            Assert.That(result, Is.EqualTo(updatedHold));

            var retrieved = await _repository.GetByIdAsync(hold.Id);
            Assert.That(retrieved, Is.Not.Null);
            Assert.That(retrieved!.Amount, Is.EqualTo(150m));
            Assert.That(retrieved.Reason, Does.Contain("Updated"));
            Assert.That(retrieved.Status, Is.EqualTo(HoldStatus.Released));
            Assert.That(retrieved.ReleasedAt, Is.Not.Null);
        }

        [Test]
        public async Task UpdateAsync_ShouldReturnHoldEvenIfNotExisting()
        {
            var hold = new Hold
            {
                Id = Guid.NewGuid(),
                AccountId = Guid.NewGuid(),
                Amount = 75m,
                Reason = "Non-existing",
                Status = HoldStatus.Active,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _repository.UpdateAsync(hold);

            Assert.That(result, Is.EqualTo(hold));

            var retrieved = await _repository.GetByIdAsync(hold.Id);
            Assert.That(retrieved, Is.Null);
        }
    }
}