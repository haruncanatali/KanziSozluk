using FluentValidation;

namespace KanziSozluk.Application.Users.Commands.Delete
{
    public class DeleteUserCommandValidator : AbstractValidator<DeleteUserCommand>
    {
        public DeleteUserCommandValidator()
        {
            RuleFor(c => c.Id)
                .NotNull()
                .WithMessage("Silenecek kullanıcı seçilmelidir.");
        }
    }
}
