using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Users.Queries.Dtos;
using MediatR;

namespace KanziSozluk.Application.Users.Queries.GetUser
{
    public class GetUserQuery : IRequest<BaseResponseModel<GetUserVm>>
    {
        public long Id { get; set; }
    }
}
