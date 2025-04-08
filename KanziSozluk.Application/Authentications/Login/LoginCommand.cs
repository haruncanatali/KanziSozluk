using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Managers;
using KanziSozluk.Application.Common.Mappings;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.LoginRecords.Commands.Create;
using KanziSozluk.Domain.Enums;
using KanziSozluk.Domain.Identity;
using MediatR;
using Microsoft.AspNetCore.Http;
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
            private readonly IHttpContextAccessor _httpContextAccessor;
            private readonly IApplicationContext _context;
            private readonly IIpLocationService _ipLocationService;
            private readonly IMediator _mediator;
            


            public Handler(SignInManager<User> signInManager, TokenManager tokenManager, UserManager<User> userManager, IHttpContextAccessor httpContextAccessor, IApplicationContext context, IIpLocationService ipLocationService, IMediator mediator)
            {
                _signInManager = signInManager;
                _tokenManager = tokenManager;
                _userManager = userManager;
                _httpContextAccessor = httpContextAccessor;
                _context = context;
                _ipLocationService = ipLocationService;
                _mediator = mediator;
            }

            public async Task<BaseResponseModel<LoginDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
            {
                LoginDto loginViewModel = new LoginDto();

                User? appUser = await _userManager.FindByEmailAsync(request.Username) ?? 
                                await _userManager.FindByNameAsync(request.Username);

                if (appUser != null)
                {
                    string? ip = _httpContextAccessor?.HttpContext?.Request?.Headers?["X-Forwarded-For"]
                        .FirstOrDefault().SafeToString();

                    if (ip.IsNullOrWhiteSpaceOrEmpty())
                    {
                        ip = _httpContextAccessor?.HttpContext?.Connection?.RemoteIpAddress.ToString();
                    }

                    var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

                    if (environment.SafeEquals("Development"))
                    {
                        using var client = new HttpClient();
                        ip = await client.GetStringAsync("https://api.ipify.org", cancellationToken);
                    }

                    if (appUser.EmailConfirmed.PNot())
                    {
                        await SetUserLoginRecordAsync(ip, _context, _httpContextAccessor, _ipLocationService, _mediator, message: "Onaylanmamış E-Posta", isSuccessfull: false, userId: appUser.Id);
                        throw new BadRequestException("E-Posta hesabınıza gelen hesap doğrulama linkini onaylamalısınız.");
                    }

                    SignInResult result = await _signInManager.PasswordSignInAsync(appUser.UserName, request.Password,
                        false, false);

                    if (result.Succeeded)
                    {
                        if (appUser.Status == UserStatus.Passive)
                        {
                            await SetUserLoginRecordAsync(ip, _context, _httpContextAccessor, _ipLocationService, _mediator, message: "Pasif Üyelik", isSuccessfull: false, userId: appUser.Id);
                            throw new BadRequestException("Üyeliğiniz pasif durumdadır.");
                        }
                        else
                        {
                            loginViewModel = await _tokenManager.GenerateToken(appUser);
                            appUser.RefreshToken = loginViewModel.RefreshToken;
                            appUser.RefreshTokenExpiredTime = loginViewModel.RefreshTokenExpireTime;
                            await _userManager.UpdateAsync(appUser);
                            await SetUserLoginRecordAsync(ip, _context, _httpContextAccessor, _ipLocationService, _mediator, message: "Başarılı", isSuccessfull: true, userId: appUser.Id);
                            return BaseResponseModel<LoginDto>.Success(data: loginViewModel, $"Kullanıcı başarıyla giriş yaptı. Kullanıcı :{request.Username}");
                        }
                    }
                    else
                    {
                        appUser.AccessFailedCount += 1;
                        await _userManager.UpdateAsync(appUser);
                        await SetUserLoginRecordAsync(ip, _context, _httpContextAccessor, _ipLocationService, _mediator, message: "Şifre", userId:appUser.Id, isSuccessfull: false);
                    }
                }

                throw new BadRequestException($"Giriş yapılmak istenen kullanıcı bulunamadı. Kullanıcı adı :{request.Username}");
            }

            private async Task SetUserLoginRecordAsync(string ip,
                IApplicationContext context,
                IHttpContextAccessor httpContextAccessor,
                IIpLocationService ipLocationService,
                IMediator mediator,
                string message,
                bool isSuccessfull = false,
                long userId = 0)
            {
                IpApiResponse ipLocationResponse = await ipLocationService.GetLocationFromIpAsync(ip);

                CreateLoginRecordCommand cmd = new CreateLoginRecordCommand
                {
                    As = ipLocationResponse.As,
                    City = ipLocationResponse.City,
                    Country = ipLocationResponse.Country,
                    CountryCode = ipLocationResponse.CountryCode,
                    CreatedBy = userId,
                    Isp = ipLocationResponse.Isp,
                    Lat = ipLocationResponse.Lat,
                    Lon = ipLocationResponse.Lon,
                    Org = ipLocationResponse.Org,
                    OperatingSystem = httpContextAccessor?.HttpContext?.Request?.Headers["User-Agent"].FirstOrDefault().SafeToString() ?? "",
                    Region = ipLocationResponse.Region,
                    RegionName = ipLocationResponse.RegionName,
                    SessionId = httpContextAccessor.HttpContext?.Request?.Cookies[".AspNetCore.Identity.Application"],//httpContextAccessor?.HttpContext?.Session?.Id ?? "",
                    Timezone = ipLocationResponse.Timezone,
                    Zip = ipLocationResponse.Zip,
                    IpAddress = ip,
                    Message = message,
                    IsSuccessfull = isSuccessfull
                };

                await mediator.Send(cmd);
            }
        }
    }
}
