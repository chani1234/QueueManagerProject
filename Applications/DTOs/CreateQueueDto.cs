  public record CreateQueueDto(
        string Description,
        int Priority,
        string CreatedBy,
        string Status
    );