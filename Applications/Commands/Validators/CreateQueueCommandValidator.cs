using FluentValidation;
using QueueManager.Application.Commands;
namespace QueueManager.Application.Commands
{
    public class CreateQueueCommandValidator : AbstractValidator<CreateQueueCommand>
    {
        public CreateQueueCommandValidator()
        {
            RuleFor(x => x.description).NotEmpty().WithMessage("Description is required");
            RuleFor(x => x.priority).GreaterThan(0).WithMessage("Priority must be greater than 0");
            RuleFor(x => x.createdBy).NotEmpty();
            RuleFor(x => x.Status).NotEmpty();
        }
    }
}
