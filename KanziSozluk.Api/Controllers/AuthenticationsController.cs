using KanziSozluk.Application.Authentications.HardPasswordChange;
using KanziSozluk.Application.Authentications.Login;
using KanziSozluk.Application.Authentications.RefreshToken;
using KanziSozluk.Application.Common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KanziSozluk.Api.Controllers
{
    [AllowAnonymous]
    public class AuthenticationsController : BaseController
    {
        [HttpPost]
        [Route("login")]
        public async Task<ActionResult<ActionResult<LoginDto>>> Login(LoginCommand loginModel)
        {
            return Ok(await Mediator.Send(loginModel));
        }

        [HttpPost]
        [Route("password-change")]
        public async Task<ActionResult<BaseResponseModel<long>>> HardPasswordChange(HardPasswordChangeCommand request)
        {
            return Ok(await Mediator.Send(request));
        }

        [HttpGet]
        [Route("refreshtoken")]
        public async Task<ActionResult<ActionResult<LoginDto>>> RefreshToken(string refreshToken)
        {
            return Ok(await Mediator.Send(new RefreshTokenCommand { RefreshToken = refreshToken }));
        }
    }
}
