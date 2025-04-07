using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.LoginRecords.Commands.Update
{
    public class UpdateLoginRecordCommand : IRequest<BaseResponseModel<long>>
    {
        public long Id { get; set; }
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

        public class Handler : IRequestHandler<UpdateLoginRecordCommand, BaseResponseModel<long>>
        {
            private readonly IApplicationContext _context;

            public Handler(IApplicationContext context)
            {
                _context = context;
            }

            public async Task<BaseResponseModel<long>> Handle(UpdateLoginRecordCommand request, CancellationToken cancellationToken)
            {
                LoginRecord? loginRecord = await _context
                    .LoginRecords
                    .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

                if (loginRecord == null)
                    throw new BadRequestException("Güncellenecek iriş kaydı sistemde bulunamadı.");

                loginRecord.CreatedBy = request.CreatedBy;
                loginRecord.IpAddress = request.IpAddress;
                loginRecord.SessionId = request.SessionId;
                loginRecord.Country = request.Country;
                loginRecord.CountryCode = request.CountryCode;
                loginRecord.Region = request.Region;
                loginRecord.RegionName = request.RegionName;
                loginRecord.City = request.City;
                loginRecord.Zip = request.Zip;
                loginRecord.Lat = request.Lat;
                loginRecord.Lon = request.Lon;
                loginRecord.Timezone = request.Timezone;
                loginRecord.Isp = request.Isp;
                loginRecord.Org = request.Org;
                loginRecord.As = request.As;
                loginRecord.OperatingSystem = request.OperatingSystem;
                loginRecord.Message = request.Message;
                loginRecord.IsSuccessfull = request.IsSuccessfull;

                await _context.SaveChangesAsync(cancellationToken);

                return BaseResponseModel<long>.Success(loginRecord.Id, "Giriş kaydı başarıyla güncellendi.");
            }
        }
    }
}
