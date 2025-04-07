using AutoMapper;
using AutoMapper.QueryableExtensions;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.LoginRecords.Queries.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.LoginRecords.Queries.GetLoginRecord
{
    public class GetLoginRecordQueryHandler : IRequestHandler<GetLoginRecordQuery, BaseResponseModel<GetLoginRecordVm>>
    {
        private readonly IApplicationContext _context;
        private readonly IMapper _mapper;

        public GetLoginRecordQueryHandler(IApplicationContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<BaseResponseModel<GetLoginRecordVm>> Handle(GetLoginRecordQuery request, CancellationToken cancellationToken)
        {
            LoginRecordDto? loginRecord = await _context
                .LoginRecords
                .Where(c => c.Id == request.Id)
                .ProjectTo<LoginRecordDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);

            return BaseResponseModel<GetLoginRecordVm>
                .Success(
                    new GetLoginRecordVm{LoginRecord = loginRecord},
                    loginRecord == null ? "Giriş kaydı bulunamadı." : "Giriş kaydı başarıyla getirildi.");
        }
    }
}
