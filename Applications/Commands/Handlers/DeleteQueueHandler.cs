using MediatR;
using QueueManager.Infrastructure.Persistence;
using System.Threading;
using System.Threading.Tasks;
using System;
using System.Collections;
using QueueManager.Domain.Entities;
using Queue = QueueManager.Domain.Entities.Queue;
using Microsoft.Extensions.Logging;

namespace QueueManager.Application.Commands
{
    public class DeleteQueueHandler (IMongoRepository<Queue> repository,ILogger<DeleteQueueHandler> logger): IRequestHandler<DeleteQueueCommand, bool>
    {
        private readonly IMongoRepository<Queue> _repository= repository;
        private readonly ILogger<DeleteQueueHandler> _logger= logger;


        public async Task<bool> Handle(DeleteQueueCommand request, CancellationToken cancellationToken)
        {
            Queue existing = await _repository.GetByIdAsync(request.Id);
            if (existing == null) {
                _logger.LogInformation( "queue not existing");
                return false;
            };

            await _repository.DeleteAsync(request.Id);
            return true;
        }
    }
}
