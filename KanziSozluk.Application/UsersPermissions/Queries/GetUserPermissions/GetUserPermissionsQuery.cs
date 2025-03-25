using KanziSozluk.Application.Common.Models;
using MediatR;

namespace KanziSozluk.Application.UsersPermissions.Queries.GetUserPermissions
{
    public class GetUserPermissionsQuery : IRequest<BaseResponseModel<GetUserPermissionsVm>>
    {
        public long UserId { get; set; }
    }
}
