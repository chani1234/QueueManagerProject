
using AutoMapper;
using QueueManager.Application.Commands;
using QueueManager.Application.DTOs;
using QueueManager.Domain.Entities;

namespace QueueManager.Application.Mapping
{
    public class QueueProfile : Profile
    {
        public QueueProfile()
        {

            CreateMap<CreateQueueDto, CreateQueueCommand>();

            CreateMap<UpdateQueueDto, UpdateQueueCommand>()
                .ConstructUsing((dto, context) =>
                    new UpdateQueueCommand((Guid)context.Items["Id"], dto.CreatedBy, dto.Status, dto.Priority, dto.Description));

            CreateMap<CreateQueueCommand, Queue>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));


            CreateMap<UpdateQueueCommand, Queue>();

            CreateMap<Queue, QueueDto>();
            CreateMap<QueueDto, Queue>();

        }
    }
}

