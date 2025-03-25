using FluentValidation;

namespace KanziSozluk.Application.TopicCategories.Commands.Create
{
    public class CreateTopicCategoryCommandValidator : AbstractValidator<CreateTopicCategoryCommand>
    {
        public CreateTopicCategoryCommandValidator()
        {
            RuleFor(c => c.Name)
                .NotEmpty()
                .WithMessage("Başlık kategorisi adı boş olamaz.")
                .Length(1, 25)
                .WithMessage("Başlık kategorisi adı [1-25] karakter aralığından oluşmak zorundadır.");
            RuleFor(c => c.Description)
                .MaximumLength(2500)
                .WithMessage("Başlık kategorisi açıklaması en fazla 2500 karakterden oluşmak zorundadır.");
        }
    }
}
