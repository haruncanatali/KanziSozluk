using FluentValidation;

namespace KanziSozluk.Application.Complaints.Commands.Delete
{
    public class DeleteComplaintCommandValidator : AbstractValidator<DeleteComplaintCommand>
    {
        public DeleteComplaintCommandValidator()
        {
            RuleFor(c => c.Id)
                .NotNull()
                .WithMessage("Şikayet seçilmeldir.");
        }
    }
}
