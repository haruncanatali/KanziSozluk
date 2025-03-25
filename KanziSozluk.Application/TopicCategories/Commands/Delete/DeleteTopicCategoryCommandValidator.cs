using FluentValidation;

namespace KanziSozluk.Application.TopicCategories.Commands.Delete
{
    public class DeleteTopicCategoryCommandValidator : AbstractValidator<DeleteTopicCategoryCommand>
    {
        public DeleteTopicCategoryCommandValidator()
        {
            RuleFor(c => c.Id)
                .NotNull()
                .WithMessage("Silinecek başlık kategorisi seçilmelidir.");
        }
    }
}
