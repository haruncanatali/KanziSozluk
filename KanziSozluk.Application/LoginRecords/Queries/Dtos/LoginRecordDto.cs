using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Mappings;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Entities;

namespace KanziSozluk.Application.LoginRecords.Queries.Dtos
{
    public class LoginRecordDto : BaseDto,IMapFrom<LoginRecord>
    {
        public string IpAddress { get; set; }
        public string SessionId { get; set; }
        public string Country { get; set; }
        public string CountryCode { get; set; }
        public string Region { get; set; }
        public string RegionName { get; set; }
        public string City { get; set; }
        public string Zip { get; set; }
        public double Lat { get; set; }
        public double Lon { get; set; }
        public string Timezone { get; set; }
        public string Isp { get; set; }
        public string Org { get; set; }
        public string As { get; set; }
        public string OperatingSystem { get; set; }
        public bool IsSuccessfull { get; set; }
        public string Message { get; set; }

        public string CreatedAtTxt { get; set; }
        public string UpdatedAtTxt { get; set; }

        public void Mapping(MappingProfile profile)
        {
            profile.CreateMap<LoginRecord, LoginRecordDto>()
                .ForMember(dest => dest.CreatedAtTxt, opt =>
                    opt.MapFrom(c => c.CreatedAt.ToPrivateDateString(true)))
                .ForMember(dest => dest.UpdatedAtTxt, opt =>
                    opt.MapFrom(c => c.UpdatedAt.ToPrivateNullableDateString(true)));
        }
    }
}
