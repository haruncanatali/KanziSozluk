using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Entities;
using MediatR;

namespace KanziSozluk.Application.LoginRecords.Commands.Create
{
    public class CreateLoginRecordCommand : IRequest<BaseResponseModel<long>>
    {
        public long CreatedBy { get; set; }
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
        public string Message { get; set; }
        public bool IsSuccessfull { get; set; }

        public class Handler : IRequestHandler<CreateLoginRecordCommand, BaseResponseModel<long>>
        {
            private readonly IApplicationContext _context;

            public Handler(IApplicationContext context)
            {
                _context = context;
            }

            public async Task<BaseResponseModel<long>> Handle(CreateLoginRecordCommand request, CancellationToken cancellationToken)
            {
                LoginRecord loginRecord = new LoginRecord
                {
                    CreatedBy = request.CreatedBy,
                    IpAddress = request.IpAddress,
                    SessionId = request.SessionId,
                    Country = request.Country,
                    CountryCode = request.CountryCode,
                    Region = request.Region,
                    RegionName = request.RegionName,
                    City = request.City,
                    Zip = request.Zip,
                    Lat = request.Lat,
                    Lon = request.Lon,
                    Timezone = request.Timezone,
                    Isp = request.Isp,
                    Org = request.Org,
                    As = request.As,
                    OperatingSystem = request.OperatingSystem,
                    Message = request.Message,
                    IsSuccessfull = request.IsSuccessfull
                };

                await _context.LoginRecords.AddAsync(loginRecord, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);

                return BaseResponseModel<long>.Success(loginRecord.Id, "Giriş kaydı başarıyla eklendi.");
            }
        }
    }
}
