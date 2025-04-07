using FluentValidation;

namespace KanziSozluk.Application.LoginRecords.Commands.Delete
{
    public class DeleteLoginRecordCommandValidator : AbstractValidator<DeleteLoginRecordCommand>
    {
        public DeleteLoginRecordCommandValidator()
        {
            RuleFor(c => c.Id)
                .NotNull()
                .WithMessage("Silinecek giriş kaydı seçilmelidir.");
        }
    }
}
