using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Managers;
using KanziSozluk.Application.Common.Mappings;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace KanziSozluk.Application.Authentications.Login
{
    public class LoginCommand : IRequest<BaseResponseModel<LoginDto>>, IMapFrom<User>
    {
        public string Username { get; set; }
        public string Password { get; set; }

        public class Handler : IRequestHandler<LoginCommand, BaseResponseModel<LoginDto>>
        {
            private readonly SignInManager<User> _signInManager;
            private readonly TokenManager _tokenManager;
            private readonly UserManager<User> _userManager;

            public Handler(SignInManager<User> signInManager, TokenManager tokenManager, UserManager<User> userManager)
            {
                _signInManager = signInManager;
                _tokenManager = tokenManager;
                _userManager = userManager;
            }

            public async Task<BaseResponseModel<LoginDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
            {
                LoginDto loginViewModel = new LoginDto();

                User? appUser = await _userManager.FindByEmailAsync(request.Username) ?? 
                                await _userManager.FindByNameAsync(request.Username);

                if (appUser != null)
                {

                    if (appUser.EmailConfirmed.PNot())
                        throw new BadRequestException("E-Posta hesabınıza gelen hesap doğrulama linkini onaylamalısınız.");

                    SignInResult result = await _signInManager.PasswordSignInAsync(appUser.UserName, request.Password,
                        false, false);

                    if (result.Succeeded)
                    {
                        loginViewModel = await _tokenManager.GenerateToken(appUser);
                        appUser.RefreshToken = loginViewModel.RefreshToken;
                        appUser.RefreshTokenExpiredTime = loginViewModel.RefreshTokenExpireTime;
                        await _userManager.UpdateAsync(appUser);
                        return BaseResponseModel<LoginDto>.Success(data: loginViewModel, $"Kullanıcı başarıyla giriş yaptı. Kullanıcı :{request.Username}");
                    }
                    else
                    {
                        appUser.AccessFailedCount += 1;
                        await _userManager.UpdateAsync(appUser);
                    }
                }

                throw new BadRequestException($"Giriş yapılmak istenen kullanıcı bulunamadı. Kullanıcı adı :{request.Username}");
            }
        }
    }
}
