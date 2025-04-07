using AutoMapper;
using AutoMapper.QueryableExtensions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.LoginRecords.Queries.Dtos;
using MediatR;

namespace KanziSozluk.Application.LoginRecords.Queries.GetLoginRecords
{
    public class GetLoginRecordsQueryHandler : IRequestHandler<GetLoginRecordsQuery, BaseResponseModel<GetLoginRecordsVm>>
    {
        private readonly IApplicationContext _context;
        private readonly IMapper _mapper;

        public GetLoginRecordsQueryHandler(IApplicationContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<BaseResponseModel<GetLoginRecordsVm>> Handle(GetLoginRecordsQuery request, CancellationToken cancellationToken)
        {
            var query = _context
                .LoginRecords
                .Where(c =>
                    (request.UserId == null || c.CreatedBy == request.UserId) &&
                    (request.IpAddress == null || c.IpAddress.SafeEquals(request.IpAddress, StringComparison.Ordinal)) &&
                    (request.SessionId == null || c.SessionId.SafeEquals(request.SessionId, StringComparison.Ordinal)))
                .ProjectTo<LoginRecordDto>(_mapper.ConfigurationProvider);

            var (loginRecords, totalSize) = await query.PagingListAsync(request.Page, request.PageSize, cancellationToken);

            return BaseResponseModel<GetLoginRecordsVm>.Success(new GetLoginRecordsVm
            {
                Total = totalSize,
                Page = request.Page,
                PageSize = request.PageSize,
                LoginRecords = loginRecords
            }, "Kayıtlar başarıyla getirildi.");
        }
    }
}
