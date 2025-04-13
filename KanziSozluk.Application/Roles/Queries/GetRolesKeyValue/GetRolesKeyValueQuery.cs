using KanziSozluk.Application.Common.Models;
using MediatR;

namespace KanziSozluk.Application.Roles.Queries.GetRolesKeyValue
{
    public class GetRolesKeyValueQuery : IRequest<BaseResponseModel<GetRolesKeyValueVm>>
    {
    }
}
