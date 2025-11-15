using MediatR;
using QueueManager.Domain.Entities;
using QueueManager.Infrastructure.Persistence;
using QueueManager.Application.DTOs;
using System.Threading;
using System.Threading.Tasks;
using System;
using AutoMapper;
using Microsoft.Extensions.Logging;

namespace QueueManager.Application.Commands
{
    public class UpdateQueueHandler(IMongoRepository<Queue> repository, IMapper mapper, ILogger<UpdateQueueHandler> logger) : IRequestHandler<UpdateQueueCommand, QueueDto>
    {
        private readonly IMongoRepository<Queue> _repository = repository;
        private readonly IMapper _mapper = mapper;
        private readonly ILogger<UpdateQueueHandler> _logger = logger;

        public async Task<QueueDto> Handle(UpdateQueueCommand request, CancellationToken cancellationToken)
        {
            Queue existing = await _repository.GetByIdAsync(request.Id);
            if (existing == null)
            {
                _logger.LogInformation($"Queue with Id {request.Id} was not found.");
                return null;
            }

            _mapper.Map(request, existing); 

            await _repository.UpdateAsync(request.Id, existing);
            return _mapper.Map<QueueDto>(existing);
        }
    }
}
