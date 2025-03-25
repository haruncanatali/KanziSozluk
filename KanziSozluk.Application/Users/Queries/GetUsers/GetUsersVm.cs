using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Users.Queries.Dtos;

namespace KanziSozluk.Application.Users.Queries.GetUsers
{
    public class GetUsersVm : PaginatedData
    {
        public List<UserDto> Users { get; set; }
    }
}
