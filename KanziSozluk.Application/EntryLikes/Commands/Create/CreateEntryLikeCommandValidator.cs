using FluentValidation;

namespace KanziSozluk.Application.EntryLikes.Commands.Create
{
    public class CreateEntryLikeCommandValidator : AbstractValidator<CreateEntryLikeCommand>
    {
        public CreateEntryLikeCommandValidator()
        {
            RuleFor(x => x.EntryId)
                .NotNull()
                .WithMessage("Konu maddesi belirtilmelidir.");
            RuleFor(c => c.IsUpvote)
                .NotNull()
                .WithMessage("Beğeni türü belirtilmelidir.");
        }
    }
}
