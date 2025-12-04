using Library.DTO.Borrowing;
using Library.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Tests
{
    internal class SubscriptionRepositoryTests
    {
        private const string ConnectionString =
        "Server=MIQA123\\SQLSERVER;Database=G07_Library_TEST;Integrated Security=True;TrustServerCertificate=True;";

        private SubscriptionRepository _repository = new(ConnectionString);

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            DatabaseHelper.ClearDatabase();
            DatabaseHelper.SeedDatabase();
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            DatabaseHelper.ClearDatabase();
        }

        [Test]
        public void Insert_ShouldInsert()
        {
            SubscriptionDto subscription = new()
            {
                SubscriptionID = 1,
                CustomerId = 1,
                DurationType = 1,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddYears(1),
                Price = 49.99m
            };

            // Act
            int newSubscriptionId = _repository.Insert(subscription);
            SubscriptionDto? insertedSubscription = _repository.GetById(newSubscriptionId);

            // Assert
            Assert.That(newSubscriptionId, Is.GreaterThan(0));
            Assert.That(newSubscriptionId, Is.EqualTo(insertedSubscription!.SubscriptionID));
            Assert.That(insertedSubscription, Is.Not.Null);
            Assert.That(insertedSubscription!.CustomerId, Is.EqualTo(subscription.CustomerId));
            Assert.That(insertedSubscription.DurationType, Is.EqualTo(subscription.DurationType));
            Assert.That(insertedSubscription.StartDate.Date, Is.EqualTo(subscription.StartDate.Date));
            Assert.That(insertedSubscription.EndDate.Date, Is.EqualTo(subscription.EndDate.Date));
            Assert.That(insertedSubscription.Price, Is.EqualTo(subscription.Price));
        }

        [Test]
        public void Insert_ShouldNotInsert()
        {
            SubscriptionDto subscription = new()
            {
                SubscriptionID = 0,
                CustomerId = 1,
            };

            // Act & Assert
            Assert.Throws<SqlException>(() => _repository.Insert(subscription));
        }

        [Test]
        public void Update_ShouldUpdate()
        {
            SubscriptionDto subscription = _repository.GetById(1)!;
            subscription.Price = 59.99m;
            subscription.EndDate = subscription.EndDate.AddMonths(1);

            // Act 
            _repository.Update(subscription);
            SubscriptionDto? updatedSubscription = _repository.GetById(1);

            // Assert
            Assert.That(updatedSubscription, Is.Not.Null);
            Assert.That(updatedSubscription!.Price, Is.EqualTo(subscription.Price));
            Assert.That(updatedSubscription.EndDate.Date, Is.EqualTo(subscription.EndDate.Date));
        }

        [Test]
        public void Update_ShouldNotUpdate()
        {
            SubscriptionDto subscription = _repository.GetById(1)!;
            subscription.SubscriptionID = 0;

            // Act & Assert
            Assert.Throws<SqlException>(() => _repository.Update(subscription));
        }

        [Test]
        public void Delete_ShouldDelete()
        {
            // Act
            _repository.Delete(2);
            SubscriptionDto? deletedSubscription = _repository.GetById(2);

            // Assert
            Assert.That(deletedSubscription, Is.Null);
        }

        [Test]
        public void Delete_ShouldNotDelete_NonexistentId()
        {
            // Act & Assert 
            Assert.DoesNotThrow(() => _repository.Delete(9999));
        }

        [Test]
        public void GetById_ShouldReturnSubscription_WhenFound()
        {
            // Act 
            SubscriptionDto? subscription = _repository.GetById(1);

            // Assert
            Assert.That(subscription, Is.Not.Null);
            Assert.That(subscription!.SubscriptionID, Is.EqualTo(1));
        }

        [Test]
        public void GetById_ShouldReturnNull_WhenNotFound()
        {
            // Act
            SubscriptionDto? subscription = _repository.GetById(9999);

            // Assert
            Assert.That(subscription, Is.Null);
        }

        [Test]
        public void Search_ShouldReturnActiveSubscriptions()
        {
            // Act 
            IEnumerable<SubscriptionDto> results = _repository.Search("Subscription");

            // Assert
            Assert.That(results, Is.Not.Empty);
            Assert.That(results.All(s => s.IsActive));
        }

        [Test]
        public void Search_ShouldReturnEmpty_WhenNoResults()
        {
            // Act 
            IEnumerable<SubscriptionDto> subscriptions = _repository.Search("NonExistentSubscription");

            // Assert
            Assert.That(subscriptions, Is.Empty);
        }
    }
}
