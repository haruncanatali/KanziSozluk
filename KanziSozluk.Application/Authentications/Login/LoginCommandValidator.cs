using FluentValidation;
using KanziSozluk.Application.Common.Models;

namespace KanziSozluk.Application.Authentications.Login
{
    public class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator()
        {
            RuleFor(x => x.Password).NotEmpty().WithMessage("Şifre boş olamaz.");
            RuleFor(x => x.Username).NotEmpty().WithMessage("Kullanıcı adı/e-posta boş olamaz.");
        }
    }
}
