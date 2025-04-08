using AutoMapper;
using AutoMapper.QueryableExtensions;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.LoginRecords.Queries.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.LoginRecords.Queries.GetLastLoginRecord
{
    public class GetLastLoginRecordQueryHandler : IRequestHandler<GetLastLoginRecordQuery, BaseResponseModel<GetLastLoginRecordVm>>
    {
        private readonly IApplicationContext _context;
        private readonly IMapper _mapper;

        public GetLastLoginRecordQueryHandler(IApplicationContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<BaseResponseModel<GetLastLoginRecordVm>> Handle(GetLastLoginRecordQuery request, CancellationToken cancellationToken)
        {
            LoginRecordDto? loginRecord = await
                _context
                    .LoginRecords
                    .Where(c => c.CreatedBy == request.UserId && c.IsSuccessfull == request.IsSuccessFull)
                    .ProjectTo<LoginRecordDto>(_mapper.ConfigurationProvider)
                    .OrderByDescending(c => c.CreatedAt)
                    .FirstOrDefaultAsync(cancellationToken);

            return BaseResponseModel<GetLastLoginRecordVm>.Success(new GetLastLoginRecordVm{LoginRecord = loginRecord}, "Başarılı bir şekilde istek atıldı.");
        }
    }
}
