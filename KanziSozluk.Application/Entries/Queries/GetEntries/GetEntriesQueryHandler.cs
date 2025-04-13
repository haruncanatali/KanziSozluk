using AutoMapper;
using AutoMapper.QueryableExtensions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Entries.Queries.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Entries.Queries.GetEntries
{
    public class GetEntriesQueryHandler : IRequestHandler<GetEntriesQuery, BaseResponseModel<GetEntriesVm>>
    {
        private readonly IApplicationContext _context;
        private readonly IMapper _mapper;

        public GetEntriesQueryHandler(IApplicationContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<BaseResponseModel<GetEntriesVm>> Handle(GetEntriesQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Entries
                .Include(c => c.Topic)
                .Include(e => e.User)
                .Include(e => e.EntryLikes)
                .Where(c =>
                    (request.TopicId == null || c.TopicId == request.TopicId) &&
                    (request.EntryStatus == null || c.Status == request.EntryStatus) &&
                    (request.TopicStatus == null || c.Topic.Status == request.TopicStatus) &&
                    (request.CreatedBy == null || c.CreatedBy == request.CreatedBy) &&
                    (request.EntryId == null || c.Id == request.EntryId)
                )
                .ProjectTo<EntryDto>(_mapper.ConfigurationProvider);

            var (entries, totalSize) = await query.PagingListAsync(request.Page, request.PageSize, cancellationToken);

            return BaseResponseModel<GetEntriesVm>.Success(new GetEntriesVm
            {
                Entries = entries,
                Page = request.Page,
                PageSize = request.PageSize,
                Total = totalSize
            });
        }
    }
}
