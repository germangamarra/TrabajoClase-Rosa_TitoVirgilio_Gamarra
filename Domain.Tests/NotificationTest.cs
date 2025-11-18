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
        public void CreateLowStock_ValidData_CreatesNotification()
        {
            DateTime before = DateTime.UtcNow;

            Notification n = Notification.CreateLowStock(
                ValidUserId,
                ValidItemId,
                ValidMessage,
                ValidStock,
                ValidThreshold
            );

            DateTime after = DateTime.UtcNow;

            Assert.AreEqual(ValidUserId, n.UserId);
            Assert.AreEqual(ValidItemId, n.ItemId);
            Assert.AreEqual(NotificationType.LowStock, n.Type);
            Assert.AreEqual(ValidMessage, n.Message);
            Assert.AreEqual(ValidStock, n.StockAtCreation);
            Assert.AreEqual(ValidThreshold, n.Threshold);
            Assert.IsFalse(n.IsRead, "Una notificación debe crearse como no leída.");

            Assert.IsTrue(
                n.CreatedAt >= before && n.CreatedAt <= after,
                "CreatedAt debe ser la fecha actual en UTC."
            );
        }
        
        [TestMethod]
        public void CreateLowStock_InvalidUserId_ThrowsException()
        {
            int invalidUserId = 0;

            Assert.ThrowsException<ArgumentException>(
                () => Notification.CreateLowStock(
                    invalidUserId,
                    ValidItemId,
                    ValidMessage,
                    ValidStock,
                    ValidThreshold
                )
            );
        }

        [TestMethod]
        public void CreateLowStock_InvalidItemId_ThrowsException()
        {
            int invalidItemId = -3;

            Assert.ThrowsException<ArgumentException>(
                () => Notification.CreateLowStock(
                    ValidUserId,
                    invalidItemId,
                    ValidMessage,
                    ValidStock,
                    ValidThreshold
                )
            );
        }
        [DataTestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow("   ")]
        public void CreateLowStock_InvalidMessage_ThrowsException(string invalidMessage)
        {
            Assert.ThrowsException<ArgumentException>(
                () => Notification.CreateLowStock(
                    ValidUserId,
                    ValidItemId,
                    invalidMessage,
                    ValidStock,
                    ValidThreshold
                )
            );
        }
        
        [TestMethod]
        public void MarkAsRead_SetsIsReadTrue()
        {
            Notification notif = Notification.CreateLowStock(
                ValidUserId,
                ValidItemId,
                ValidMessage,
                ValidStock,
                ValidThreshold
            );

            Assert.IsFalse(notif.IsRead, "La notificación debe iniciar como no leída.");

            notif.MarkAsRead();

            Assert.IsTrue(notif.IsRead);
        }
        
        [TestMethod]
        public void MarkAsRead_MultipleCalls_KeepsIsReadTrue()
        {
            Notification notif = Notification.CreateLowStock(
                ValidUserId,
                ValidItemId,
                ValidMessage,
                ValidStock,
                ValidThreshold
            );

            notif.MarkAsRead();
            notif.MarkAsRead();
            notif.MarkAsRead();

            Assert.IsTrue(notif.IsRead);
        }
        
        [TestMethod]
        public void CreateLowStock_AlwaysSetsTypeToLowStock()
        {
            Notification notif = Notification.CreateLowStock(
                ValidUserId,
                ValidItemId,
                ValidMessage,
                ValidStock,
                ValidThreshold
            );

            Assert.AreEqual(NotificationType.LowStock, notif.Type);
        }

    }
}