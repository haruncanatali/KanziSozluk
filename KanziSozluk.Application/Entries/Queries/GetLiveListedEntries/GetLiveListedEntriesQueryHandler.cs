using AutoMapper;
using AutoMapper.QueryableExtensions;
using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Entries.Queries.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Entries.Queries.GetLiveListedEntries
{
    public class GetLiveListedEntriesQueryHandler : IRequestHandler<GetLiveListedEntriesQuery, BaseResponseModel<GetLiveListedEntriesVm>>
    {
        private readonly IApplicationContext _context;
        private readonly IMapper _mapper;

        public GetLiveListedEntriesQueryHandler(IApplicationContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<BaseResponseModel<GetLiveListedEntriesVm>> Handle(GetLiveListedEntriesQuery request, CancellationToken cancellationToken)
        {
            var topic = await _context.Topics.FirstOrDefaultAsync(c => c.Id == request.TopicId, cancellationToken);

            if (topic == null)
                throw new BadRequestException("Maddeler listelenirken ilgili konu bulunamadı.");

            var query = _context
                .Entries
                .Where(c => c.TopicId == request.TopicId)
                .Include(c => c.User)
                .Include(c => c.EntryLikes)
                .ProjectTo<LiveListedEntryDto>(_mapper.ConfigurationProvider);

            var (entries, totalSize) = await query.PagingListAsync(request.Page, request.PageSize, cancellationToken);
            
            return BaseResponseModel<GetLiveListedEntriesVm>.Success(new GetLiveListedEntriesVm
            {
                Entries = entries,
                Page = request.Page,
                PageSize = request.PageSize,
                Total = totalSize,
                TopicTitle = topic.Title,
                TopicId = topic.Id
            });
        }
    }
}
