namespace QueueManager.Infrastructure
{
    public record MongoSettings
    {
        public required string ConnectionString { get; init; } = null;
        public required string DatabaseName { get; init; }
        public required string? QueuesCollection { get; init; }
    }
}