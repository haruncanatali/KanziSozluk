using FluentValidation;
using KanziSozluk.Application.Common.Models;

namespace KanziSozluk.Application.Authentications.RefreshToken
{
    public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
    {
        public RefreshTokenCommandValidator()
        {
            RuleFor(c => c.RefreshToken).NotEmpty()
                .WithMessage("Refresh token değeri boş olamaz.");
        }
    }
}
