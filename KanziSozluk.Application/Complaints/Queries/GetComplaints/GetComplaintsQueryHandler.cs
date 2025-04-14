using AutoMapper;
using AutoMapper.QueryableExtensions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Complaints.Queries.Dtos;
using MediatR;

namespace KanziSozluk.Application.Complaints.Queries.GetComplaints
{
    public class GetComplaintsQueryHandler : IRequestHandler<GetComplaintsQuery, BaseResponseModel<GetComplaintsVm>>
    {
        private readonly IApplicationContext _context;
        private readonly IMapper _mapper;

        public GetComplaintsQueryHandler(IApplicationContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<BaseResponseModel<GetComplaintsVm>> Handle(GetComplaintsQuery request, CancellationToken cancellationToken)
        {
            var query = _context
                .Complaints
                .Where(c =>
                    (String.IsNullOrEmpty(request.Phone) || c.PhoneNumber.SafeReplace(" ", "").SafeToLower()
                        .Contains(request.Phone.SafeReplace(" ", "").SafeToLower())) &&
                    (String.IsNullOrEmpty(request.Email) || c.Email.SafeReplace(" ", "").SafeToLower()
                        .Contains(request.Email.SafeReplace(" ", "").SafeToLower())) &&
                    (String.IsNullOrEmpty(request.Name) || c.Name.SafeReplace(" ", "").SafeToLower()
                        .Contains(request.Name.SafeReplace(" ", "").SafeToLower())) &&
                    (String.IsNullOrEmpty(request.Surname) || c.Surname.SafeReplace(" ", "").SafeToLower()
                        .Contains(request.Surname.SafeReplace(" ", "").SafeToLower())) &&
                    (request.ComplaintType == null || c.ComplaintType == request.ComplaintType) &&
                    (request.ComplaintStatus == null || c.ComplaintStatus == request.ComplaintStatus) &&
                    (request.UserId == null || c.UserId == request.UserId) &&
                    (request.EntryId == null || c.EntryId == request.EntryId)
                )
                .ProjectTo<ComplaintDto>(_mapper.ConfigurationProvider);

            var (complaints, totalSize) = await query.PagingListAsync(request.Page, request.PageSize, cancellationToken);

            return BaseResponseModel<GetComplaintsVm>.Success(new GetComplaintsVm
            {
                Complaints = complaints,
                Page = request.Page,
                PageSize = request.PageSize,
                Total = totalSize
            });
        }
    }
}
