using AutoMapper;
using KanziSozluk.Application.Common.Mappings;
using KanziSozluk.Domain.Identity;

namespace KanziSozluk.Application.Roles.Queries.Dtos
{
    public class RoleDto : IMapFrom<Role>
    {
        public string Id { get; set; }
        public string Name { get; set; }

        public void Mapping(Profile profile)
        {
            profile.CreateMap<Role, RoleDto>();
        }
    }
}
