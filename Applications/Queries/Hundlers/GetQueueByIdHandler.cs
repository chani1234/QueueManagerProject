using MediatR;
using QueueManager.Infrastructure.Persistence;
using QueueManager.Domain.Entities;
using QueueManager.Application.DTOs;
using System.Threading;
using System.Threading.Tasks;
using System;
using AutoMapper;
using Microsoft.Extensions.Logging;

namespace QueueManager.Application.Queries
{
    public class GetQueueByIdHandler(IMongoRepository<Queue> repository,ILogger<GetQueueByIdHandler> logger,IMapper mapper) : IRequestHandler<GetQueueByIdQuery, QueueDto>
    {
        private readonly IMongoRepository<Queue> _repository = repository;
        private readonly IMapper _mapper = mapper;
        private readonly ILogger<GetQueueByIdHandler> _logger = logger;

        public async Task<QueueDto> Handle(GetQueueByIdQuery request, CancellationToken cancellationToken)
        {
            var a = await _repository.GetByIdAsync(request.id);
            if (a == null) {
                _logger.LogWarning("id is not supplied");
                return null;
            }
            return _mapper.Map<QueueDto>(a);
            
        }
    }
}
