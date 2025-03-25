using KanziSozluk.Application.Common.Models;
using MediatR;

namespace KanziSozluk.Application.Roles.Queries.GetRole
{
    public class GetRoleQuery : IRequest<BaseResponseModel<GetRoleVm>>
    {
        public long Id { get; set; }
    }
}
