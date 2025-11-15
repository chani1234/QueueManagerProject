using MediatR;
using QueueManager.Application.DTOs;

namespace QueueManager.Application.Queries
{
    public record GetQueueByIdQuery(Guid id) : IRequest<QueueDto>;
}