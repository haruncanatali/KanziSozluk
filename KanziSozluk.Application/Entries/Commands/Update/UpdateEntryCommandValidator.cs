using FluentValidation;

namespace KanziSozluk.Application.Entries.Commands.Update
{
    public class UpdateEntryCommandValidator : AbstractValidator<UpdateEntryCommand>
    {
        public UpdateEntryCommandValidator()
        {
            RuleFor(c => c.Id)
                .NotNull()
                .WithMessage("Güncellenecek konu maddesi seçilmelidir.");
            RuleFor(c => c.UserId)
                .NotNull()
                .WithMessage("Konu maddesi giren kullanıcı uygun olmalıdır.");
            RuleFor(c => c.TopicId)
                .NotNull()
                .WithMessage("Maddenin konusu seçilmelidir.");
            RuleFor(c => c.Content)
                .NotEmpty()
                .WithMessage("Konu maddesinin içeriğini doldurmalısınız.")
                .Length(1, 5000)
                .WithMessage("Konu maddesi [1,5000] karakter aralığından oluşmak zorundadır.");
        }
    }
}
