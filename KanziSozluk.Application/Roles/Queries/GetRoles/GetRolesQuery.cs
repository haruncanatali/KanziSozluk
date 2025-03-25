using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Roles.Queries.Dtos;
using MediatR;

namespace KanziSozluk.Application.Roles.Queries.GetRoles
{
    public class GetRolesQuery : IRequest<BaseResponseModel<GetRolesVm>>
    {
        public string? Name { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
