namespace QueueManager.Application.DTOs
{
    public record QueueDto(
        Guid Id,
        string Description,
        int Priority,
        DateTime CreatedAt,
        string CreatedBy,
        string Status
       
    );
}