using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace KanziSozluk.Application.Authentications.HardPasswordChange
{
    public class HardPasswordChangeCommand : IRequest<BaseResponseModel<long>>
    {
        public string Password { get; set; }

        public class Handler : IRequestHandler<HardPasswordChangeCommand, BaseResponseModel<long>>
        {
            private readonly UserManager<User> _userManager;
            private readonly ICurrentUserService _currentUserService;

            public Handler(UserManager<User> userManager, ICurrentUserService currentUserService)
            {
                _userManager = userManager;
                _currentUserService = currentUserService;
            }

            public async Task<BaseResponseModel<long>> Handle(HardPasswordChangeCommand request, CancellationToken cancellationToken)
            {
                User? appUser = _userManager.Users.FirstOrDefault(x => x.Id == _currentUserService.UserId);
                if (appUser != null)
                {
                    var removeResult = await _userManager.RemovePasswordAsync(appUser);
                    if (removeResult.Succeeded)
                    {
                        var addResult = await _userManager.AddPasswordAsync(appUser, request.Password);
                        if (addResult.Succeeded)
                        {
                            return BaseResponseModel<long>.Success(appUser.Id, $"Şifre değiştirildi. Güncelleme yapılan kullanıcı : {appUser.UserName}");
                        }
                        else
                        {
                            throw new BadRequestException($"Şifre değiştirilemedi. Hata meydana geldi. Güncelleme yapılamıyan kullanıcı : {appUser.UserName}");
                        }
                    }
                    else
                    {
                        throw new BadRequestException("Şifre Silinemedi!");
                    }
                }

                throw new NotFoundException(nameof(User), $"(HPCC-2) Şifre değiştirilemedi. Kullanıcı bulunamadı. Güncellenmek istenen kullanıcı ID:{_currentUserService.UserId}");
            }
        }
    }
}
