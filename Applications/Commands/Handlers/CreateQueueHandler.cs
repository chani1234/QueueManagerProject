using MediatR;
using QueueManager.Domain.Entities;
using QueueManager.Infrastructure.Persistence;
using QueueManager.Application.DTOs;
using System.Threading;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System;
using AutoMapper;

namespace QueueManager.Application.Commands
{

    public class CreateQueueHandler(IMongoRepository<Queue> repository, IMapper mapper) : IRequestHandler<CreateQueueCommand, QueueDto>
    {
        private readonly IMongoRepository<Queue> _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<QueueDto> Handle(CreateQueueCommand request, CancellationToken cancellationToken)
        {
            var queue = _mapper.Map<Queue>(request);
            await _repository.CreateAsync(queue);
            return _mapper.Map<QueueDto>(queue);
        }
    }
}
