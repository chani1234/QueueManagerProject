using MediatR;
using System;
using QueueManager.Application.DTOs;

namespace QueueManager.Application.Commands
{
    public record CreateQueueCommand(
        string createdBy,
        string Status,
        int priority,
        string description) : IRequest<QueueDto>;
}


