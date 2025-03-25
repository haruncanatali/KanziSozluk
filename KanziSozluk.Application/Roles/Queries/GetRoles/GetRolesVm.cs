using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Roles.Queries.Dtos;

namespace KanziSozluk.Application.Roles.Queries.GetRoles
{
    public class GetRolesVm : PaginatedData
    {
        public List<RoleDto> Roles { get; set; }
    }
}
