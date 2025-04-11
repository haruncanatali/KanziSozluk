using AutoMapper;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Mappings;
using KanziSozluk.Domain.Enums;
using KanziSozluk.Domain.Identity;
using System.Linq;

namespace KanziSozluk.Application.Users.Queries.Dtos
{
    public class UserDto : IMapFrom<User>
    {
        public long Id { get; set; }
        public string FirstName { get; set; }
        public string Surname { get; set; }
        public string ProfilePhoto { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public bool EmailConfirmed { get; set; }
        public DateTime Birthdate { get; set; }
        public int Age { get; set; }
        public string RoleName { get; set; }

        public Gender Gender { get; set; }
        public UserStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public long CreatedBy { get; set; }
        public long? UpdatedBy { get; set; }

        public string GenderTxt { get; set; }
        public string StatusTxt { get; set; }
        public string CreatedAtTxt { get; set; }
        public string UpdatedAtTxt { get; set; }
        public string BirthdateTxt { get; set; }
        public string EmailConfirmedTxt { get; set; }

        public void Mapping(Profile profile)
        {
            profile.CreateMap<User, UserDto>()
                .ForMember(dest => dest.GenderTxt, opt =>
                    opt.MapFrom(c => c.Gender.GetDescription()))
                .ForMember(dest => dest.StatusTxt, opt =>
                    opt.MapFrom(c => c.Status.GetDescription()))
                .ForMember(dest => dest.CreatedAtTxt, opt =>
                    opt.MapFrom(c => c.CreatedAt.ToPrivateDateString(true)))
                .ForMember(dest => dest.UpdatedAtTxt, opt =>
                    opt.MapFrom(c => c.UpdatedAt.ToPrivateNullableDateString(true)))
                .ForMember(dest => dest.BirthdateTxt, opt =>
                    opt.MapFrom(c => c.Birthdate.ToPrivateDateString(false)))
                .ForMember(dest => dest.EmailConfirmedTxt, opt =>
                    opt.MapFrom(c => c.EmailConfirmed.ToBoolTrString()))
                .ForMember(dest => dest.Age, opt =>
                    opt.MapFrom(c => c.Birthdate.ToYearDifferenceInt(true)))
                .ForMember(dest => dest.RoleName, opt =>
                    opt.MapFrom(c => String.Join(",", c.UserRoles.Select(x => x.Role.Name))));
        }
    }
}
