using FluentValidation;

namespace KanziSozluk.Application.Topics.Commands.Update
{
    public class UpdateTopicCommandValidator : AbstractValidator<UpdateTopicCommand>
    {
        public UpdateTopicCommandValidator()
        {
            RuleFor(c=>c.Id)
                .NotNull()
                .WithMessage("Güncellenecek konu seçilmelidir.");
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
