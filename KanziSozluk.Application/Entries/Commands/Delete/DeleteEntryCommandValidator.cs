using FluentValidation;

namespace KanziSozluk.Application.Entries.Commands.Delete
{
    public class DeleteEntryCommandValidator : AbstractValidator<DeleteEntryCommand>
    {
        public DeleteEntryCommandValidator()
        {
            RuleFor(c => c.Id)
                .NotNull()
                .WithMessage("Silinecek konu maddesi seçilmelidir.");
        }
    }
}
