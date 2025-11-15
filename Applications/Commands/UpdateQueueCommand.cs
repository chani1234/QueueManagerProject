using MediatR;
using System;
using QueueManager.Application.DTOs;

namespace QueueManager.Application.Commands
{
    public record UpdateQueueCommand(
        Guid Id,
        string CreatedBy,
        string Status,
        int Priority,
        string Description) :
        IRequest<QueueDto>;
}