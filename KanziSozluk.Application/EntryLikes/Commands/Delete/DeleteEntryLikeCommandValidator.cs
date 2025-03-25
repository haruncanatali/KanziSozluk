using FluentValidation;

namespace KanziSozluk.Application.EntryLikes.Commands.Delete
{
    public class DeleteEntryLikeCommandValidator : AbstractValidator<DeleteEntryLikeCommand>
    {
        public DeleteEntryLikeCommandValidator()
        {
            RuleFor(c => c.Id)
                .NotNull()
                .WithMessage("Silinecek beğeni seçilmelidir.");
        }
    }
}
