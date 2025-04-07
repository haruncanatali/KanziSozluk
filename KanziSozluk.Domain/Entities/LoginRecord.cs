using KanziSozluk.Domain.Base;
using KanziSozluk.Domain.Identity;

namespace KanziSozluk.Domain.Entities
{
    public class LoginRecord : BaseEntity
    {
        public string IpAddress { get; set; }
        public string? SessionId { get; set; }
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
    }

}
