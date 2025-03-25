using KanziSozluk.Application.UsersPermissions.Queries.Dtos;

namespace KanziSozluk.Application.UsersPermissions.Queries.GetUserPermissions
{
    public class GetUserPermissionsVm
    {
        public List<UserPermissionDto> UserPermissions { get; set; }
        public int Count { get; set; }
    }
}
