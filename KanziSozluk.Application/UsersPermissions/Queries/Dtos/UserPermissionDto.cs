using AutoMapper;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Mappings;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Entities;
using KanziSozluk.Domain.Enums;

namespace KanziSozluk.Application.UsersPermissions.Queries.Dtos
{
    public class UserPermissionDto : BaseDto, IMapFrom<UsersPermission>
    {
        public long UserId { get; set; }
        public long Permission { get; set; }

        public string PermissionTxt { get; set; }
        public string CreatedAtTxt { get; set; }

        public void Mapping(Profile profile)
        {
            profile.CreateMap<UsersPermission, UserPermissionDto>()
                .ForMember(dest => dest.PermissionTxt, opt =>
                    opt.MapFrom(c => ((UserPermission)c.Permission).GetDescription()))
                .ForMember(dest => dest.CreatedAtTxt, opt =>
                    opt.MapFrom(c => c.CreatedAt.ToPrivateDateString(true)));
        }
    }
}
