using Repository;
using Services.DTOs;
using Domain;

namespace Services;

public class NotificationService
{
    NotificatoionRepository _notificatoRepository;
    public NotificationService(NotificatoionRepository notificatoRepository)
    {
        _notificatoRepository = notificatoRepository;
    }
    
    public void markNotificationsAsRead(int id)
    {
        Notification noti = _notificatoRepository.GetNotificationById(id);
        _notificatoRepository.markAsRead(noti);
    }
    
    public List<NotificationDTO> getAllUnreadNotificationsFromUser(string userId)
    {
        List<Notification> notis = _notificatoRepository.GetAllUnreadNotificationsFromUser(userId);
        List<NotificationDTO> notiDtos = new List<NotificationDTO>();
        
        foreach (Notification noti in notis)
        {
            NotificationDTO dto = new NotificationDTO();
                dto.Id = noti.Id;
                dto.ItemId = noti.ItemId;
                dto.CreatedAt = noti.CreatedAt;
                dto.IsRead = noti.IsRead;
                dto.ItemTitle = noti.itemTitle;
                dto.UserId = noti.UserId;
            notiDtos.Add(dto);
        }

        return notiDtos;
    }

    public void createNotification(List<ItemDTO> itemDtos, string userId)
    {
        bool listIsEmpty = itemDtos == null || itemDtos.Count == 0;

        if (listIsEmpty) return;

        foreach (ItemDTO itemDto in itemDtos)
        {
            if (!NotificationAlreadyExists(userId, itemDto))
            {
                {
                    Notification notification = Notification.CreateLowStock(userId, itemDto.id, itemDto.Title);
                    _notificatoRepository.Add(notification);
                }
            }
        }
    }

    public bool NotificationAlreadyExists(string userId, ItemDTO possibleDUP) 
    {
        List<NotificationDTO> notiDtos = getAllUnreadNotificationsFromUser(userId);
        
        foreach (NotificationDTO notiDto in notiDtos)
        {
                if (notiDto.ItemId == possibleDUP.id && userId == notiDto.UserId)
                {
                    return true;
            }
        }

        return false;
    }
}