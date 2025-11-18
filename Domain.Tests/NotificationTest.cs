namespace Domain.Tests;

public class NotificationTest
{
    using System;
using Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Domain.Tests
{
    [TestClass]
    public class NotificationTests
    {
        private const int ValidUserId = 10;
        private const int ValidItemId = 5;
        private const int ValidStock = 80;
        private const int ValidThreshold = 100;

        private const string ValidMessage =
            "El stock del producto 'X' bajó por debajo del umbral";

        [TestMethod]
        public void CreateLowStock_ValidData_CreatesNotificationWithExpectedState()
        {
            var before = DateTime.UtcNow;

            var n = Notification.CreateLowStock(
                userId: ValidUserId,
                itemId: ValidItemId,
                message: ValidMessage,
                stockAtCreation: ValidStock,
                threshold: ValidThreshold);

            var after = DateTime.UtcNow;

            // Assert
            Assert.AreEqual(ValidUserId, n.UserId);
            Assert.AreEqual(ValidItemId, n.ItemId);
            Assert.AreEqual(NotificationType.LowStock, n.Type);
            Assert.AreEqual(ValidMessage, n.Message);
            Assert.AreEqual(ValidStock, n.StockAtCreation);
            Assert.AreEqual(ValidThreshold, n.Threshold);

            Assert.IsFalse(n.IsRead, "Una notificación nueva debe crearse como no leída.");

            Assert.IsTrue(n.CreatedAt >= before && n.CreatedAt <= after,
                "CreatedAt debe inicializarse con la fecha actual (UTC).");
        }
    }