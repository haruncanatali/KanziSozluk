using FluentValidation;

namespace KanziSozluk.Application.Users.Commands.VerifyAccount
{
    public class VerifyAccountCommandValidator : AbstractValidator<VerifyAccountCommand>
    {
        public VerifyAccountCommandValidator()
        {
            RuleFor(c => c.UserId)
                .NotNull()
                .WithMessage("Kullanıcı ID boş olamaz.");
            RuleFor(c => c.VerificationCode)
                .NotEmpty()
                .WithMessage("Doğrulama kodu boş olamaz.");
        }
    }
}
