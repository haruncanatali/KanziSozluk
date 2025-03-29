using AutoMapper;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Mappings;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Entities;
using KanziSozluk.Domain.Enums;

namespace KanziSozluk.Application.Complaints.Queries.Dtos
{
    public class ComplaintDto : BaseDto, IMapFrom<Complaint>
    {
        public ComplaintStatus ComplaintStatus { get; set; }
        public ComplaintType ComplaintType { get; set; }
        public string Content { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public long? UserId { get; set; }
        public long? EntryId { get; set; }

        public string ComplaintTypeTxt { get; set; }
        public string ComplaintStatusTxt { get; set; }
        public string CreatedDateTxt { get; set; }
        public string UpdatedDateTxt { get; set; }

        public void Mapping(Profile profile)
        {
            profile.CreateMap<Complaint, ComplaintDto>()
                .ForMember(dest => dest.ComplaintTypeTxt, opt =>
                    opt.MapFrom(c=>c.ComplaintType.GetDescription()))
                .ForMember(dest => dest.ComplaintStatusTxt, opt =>
                    opt.MapFrom(c=>c.ComplaintStatus.GetDescription()))
                .ForMember(dest => dest.CreatedDateTxt, opt => 
                    opt.MapFrom(c=>c.CreatedAt.ToPrivateDateString(true)))
                .ForMember(dest => dest.UpdatedDateTxt, opt => 
                    opt.MapFrom(c=>c.UpdatedAt.ToPrivateNullableDateString(true)));
        }
    }
}
