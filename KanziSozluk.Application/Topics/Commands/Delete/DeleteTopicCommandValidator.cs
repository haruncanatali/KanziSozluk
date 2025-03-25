using FluentValidation;

namespace KanziSozluk.Application.Topics.Commands.Delete
{
    public class DeleteTopicCommandValidator : AbstractValidator<DeleteTopicCommand>
    {
        public DeleteTopicCommandValidator()
        {
            RuleFor(c => c.Id)
                .NotNull()
                .WithMessage("Silinecek konuyu seçmelisiniz.");
        }
    }
}
