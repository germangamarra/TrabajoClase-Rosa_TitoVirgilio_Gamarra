namespace Repository;
using Domain;
using Microsoft.EntityFrameworkCore;

public class NotificatoionRepository
{
    private readonly SqlContext  _context;
    
    public NotificatoionRepository (SqlContext context)
    {
        if (context == null)
        {
            throw new ArgumentNullException(nameof(context));
        }

        _context = context;
    }
    
    public void Add(Notification notification)
    {
        if (notification == null)
        {
            throw new ArgumentNullException(nameof(notification));
        }

        _context.Notifications.Add(notification);
        _context.SaveChanges();
    }
    
    public List<Notification> GetAllUnreadNotificationsFromUser(string userId)
    {
        return _context.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ToList();
    }
    
    public void markAsRead(Notification notification)
    {
        if (notification == null)
        {
            throw new ArgumentNullException(nameof(notification));
        }

        notification.MarkAsRead();
        _context.SaveChanges();
    }

    public Notification GetNotificationById(int id)
    {
        return _context.Notifications
            .FirstOrDefault(n => n.Id == id);
    }
}