namespace Services.DTOs;

public class NotificationDTO
{
        public int Id { get; set; }

        public string UserId { get; set; }
        
        public string  ItemTitle { get; set; }

        public int ItemId { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsRead { get; set; }
        
}