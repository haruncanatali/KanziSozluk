using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Enums;
using KanziSozluk.Domain.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace KanziSozluk.Application.Users.Commands.VerifyAccount
{
    public class VerifyAccountCommand : IRequest<BaseResponseModel<Unit>>
    {
        public long UserId { get; set; }
        public string VerificationCode { get; set; }

        public class Handler : IRequestHandler<VerifyAccountCommand, BaseResponseModel<Unit>>
        {
            private readonly UserManager<User> _userManager;
            private readonly IMailManager _mailManager;

            public Handler(UserManager<User> userManager, IMailManager mailManager)
            {
                _userManager = userManager;
                _mailManager = mailManager;
            }

            public async Task<BaseResponseModel<Unit>> Handle(VerifyAccountCommand request, CancellationToken cancellationToken)
            {
                User? user = await _userManager.FindByIdAsync(request.UserId.ToString());

                if (user == null)
                    throw new BadRequestException("Kullanıcı bulunamadı.");
                else
                {
                    if (user.EmailConfirmed)
                    {
                        throw new BadRequestException("Bu kullanıcı zaten E-Posta doğrulamasını yapmış bulunmaktadır.");
                    }
                    else if (user.VerificationValidityTime < DateTime.Now)
                    {
                        await _mailManager.PrepareVerificationMail(_userManager, user);
                        throw new BadRequestException("Doğrulama linki geçerlilik süresi dolmuştur. Doğrulama linki tekrardan E-Posta hesabınıza gönderildi.");
                    }
                    else if (user.VerificationCode.SafeEquals(request.VerificationCode).PNot())
                    {
                        await _mailManager.PrepareVerificationMail(_userManager, user);
                        throw new BadRequestException("Doğrulama başarısız oldu. Doğrulama linki tekrardan E-Posta hesabınıza gönderildi.");
                    }
                    else
                    {
                        user.EmailConfirmed = true;
                        user.Status = UserStatus.Active;
                        return BaseResponseModel<Unit>.Success(Unit.Value, "Doğrulama başarıyla tamamlanmıştır. Lütfen giriş yapınız.");
                    }
                }
            }
        }
    }
}
