using System;

namespace Domain
{
    public enum NotificationType
    {
        LowStock = 1
    }

    public class Notification
    {
        public int Id { get; private set; }

        public int UserId { get; private set; }

        public int ItemId { get; private set; }

        public NotificationType Type { get; private set; }

        public string Message { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public bool IsRead { get; private set; }

        public int StockAtCreation { get; private set; }

        public int Threshold { get; private set; }

        // Constructor protegido para EF Core
        protected Notification() { }

        // ============================
        //  FACTORY METHOD (TDD)
        // ============================
        public static Notification CreateLowStock(
            int userId,
            int itemId,
            string message,
            int stockAtCreation,
            int threshold)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("UserId inválido", nameof(userId));
            }

            if (itemId <= 0)
            {
                throw new ArgumentException("ItemId inválido", nameof(itemId));
            }

            if (string.IsNullOrWhiteSpace(message))
            {
                throw new ArgumentException("Mensaje requerido", nameof(message));
            }

            if (threshold <= 0)
            {
                throw new ArgumentException("Umbral inválido", nameof(threshold));
            }

            Notification notif = new Notification
            {
                UserId = userId,
                ItemId = itemId,
                Message = message,
                Type = NotificationType.LowStock,
                CreatedAt = DateTime.UtcNow,
                IsRead = false,
                StockAtCreation = stockAtCreation,
                Threshold = threshold
            };

            return notif;
        }
        
        public void MarkAsRead()
        {
            IsRead = true;
        }
    }
}