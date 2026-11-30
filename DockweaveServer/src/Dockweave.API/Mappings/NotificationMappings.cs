using Dockweave.API.Contracts.Responses.Notifications;
using Dockweave.Application.Notifications.Dtos;

namespace Dockweave.API.Mappings;

public static class NotificationMappings
{
    public static NotificationResponse ToResponse(this NotificationDto dto)
    {
        return new NotificationResponse(dto.Id, dto.Code, dto.Title, dto.Message, dto.CreatedAtUtc);
    }
}
