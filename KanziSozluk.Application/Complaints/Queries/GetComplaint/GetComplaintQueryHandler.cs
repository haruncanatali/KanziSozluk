using AutoMapper;
using AutoMapper.QueryableExtensions;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Complaints.Queries.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Complaints.Queries.GetComplaint
{
    public class GetComplaintQueryHandler : IRequestHandler<GetComplaintQuery, BaseResponseModel<GetComplaintVm>>
    {
        private readonly IApplicationContext _context;
        private readonly IMapper _mapper;

        public GetComplaintQueryHandler(IApplicationContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<BaseResponseModel<GetComplaintVm>> Handle(GetComplaintQuery request, CancellationToken cancellationToken)
        {
            ComplaintDto? complaint = await _context
                .Complaints
                .Where(c => c.Id == request.Id)
                .ProjectTo<ComplaintDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);

            return BaseResponseModel<GetComplaintVm>.Success(new GetComplaintVm{Complaint = complaint}, "Şikayet başarıyla getirildi.");
        }
    }
}
