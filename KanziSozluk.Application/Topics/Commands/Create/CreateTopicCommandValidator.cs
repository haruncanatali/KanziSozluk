using FluentValidation;

namespace KanziSozluk.Application.Topics.Commands.Create
{
    public class CreateTopicCommandValidator : AbstractValidator<CreateTopicCommand>
    {
        public CreateTopicCommandValidator()
        {
            RuleFor(c => c.Title)
                .NotEmpty()
                .WithMessage("Konu başlığı girmelisiniz.")
                .Length(1, 150)
                .WithMessage("Konu başlığı [1-150] karakter aralığından oluşmalıdır.");
            RuleFor(c => c.TopicCategoryId)
                .NotNull()
                .WithMessage("Konu kategorisi seçilmelidir.");
        }
    }
}
