using MediatR;
using System;

namespace QueueManager.Application.Commands
{
    public record DeleteQueueCommand(Guid Id) : IRequest<bool>;
    
}
