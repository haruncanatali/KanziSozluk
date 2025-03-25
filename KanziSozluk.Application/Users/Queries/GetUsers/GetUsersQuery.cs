using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Enums;
using MediatR;

namespace KanziSozluk.Application.Users.Queries.GetUsers
{
    public class GetUsersQuery : IRequest<BaseResponseModel<GetUsersVm>>
    {
        public string? FirstName { get; set; }
        public string? Surname { get; set; }
        public string? Email { get; set; }
        public string? UserName { get; set; }
        public bool? EmailConfirmed { get; set; }
        public UserStatus? UserStatus { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
