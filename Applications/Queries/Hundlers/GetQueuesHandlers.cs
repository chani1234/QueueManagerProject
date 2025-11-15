using AutoMapper;
using MediatR;
using QueueManager.Application.DTOs;
using QueueManager.Domain.Entities;
using QueueManager.Infrastructure.Persistence;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace QueueManager.Application.Queries.Handlers
{
    public class GetQueuesHandler(IMongoRepository<Queue> repository, IMapper mapper) : IRequestHandler<GetQueuesQuery, IEnumerable<QueueDto>>
    {
        private readonly IMongoRepository<Queue> _repository = repository;
        private readonly IMapper _mapper = mapper;
        public async Task<IEnumerable<QueueDto>> Handle(GetQueuesQuery request, CancellationToken cancellationToken)
        {
            var entities = await _repository.GetAllAsync();

            return _mapper.Map<List<QueueDto>>(entities);


        }
    }
}
