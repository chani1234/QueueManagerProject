using MediatR;
using QueueManager.Application.DTOs;
using System.Collections.Generic;

namespace QueueManager.Application.Queries
{
    public record GetQueuesQuery() : IRequest<IEnumerable<QueueDto>>;
}
