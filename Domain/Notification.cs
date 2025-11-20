using System;

namespace Domain
{
    public class Notification
    {
        public int Id { get; private set; }

        public string UserId { get; private set; }
        
        public string itemTitle { get; private set; }

        public int ItemId { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public bool IsRead { get; private set; }
        

        
        protected Notification() { }
        
        public static Notification CreateLowStock(
            string userId,
            int itemId, string itemTitle)
        {
            if (userId == null || userId.Trim() == "") 
            {
                throw new ArgumentException("UserId inválido", nameof(userId));
            }

            if (itemId <= 0)
            {
                throw new ArgumentException("ItemId inválido", nameof(itemId));
            }

            if (itemTitle == null || itemTitle.Trim() == "")
            {
                throw new ArgumentException("invalid title", nameof(itemTitle));
            }
            

            Notification notif = new Notification
            {
                UserId = userId,
                ItemId = itemId,
                CreatedAt = DateTime.UtcNow,
                IsRead = false,
                itemTitle = itemTitle
            };

            return notif;
        }
        
        public void MarkAsRead()
        {
            IsRead = true;
        }
    }
}