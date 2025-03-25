using AutoMapper;
using AutoMapper.QueryableExtensions;
using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Entries.Queries.Dtos;
using KanziSozluk.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Entries.Queries.GetLiveListedEntriesPartial
{
    public class GetLiveListedEntriesPartialQueryHandler : IRequestHandler<GetLiveListedEntriesPartialQuery, BaseResponseModel<GetLiveListedEntriesPartialVm>>
    {
        private readonly IApplicationContext _context;
        private readonly IMapper _mapper;

        public GetLiveListedEntriesPartialQueryHandler(IApplicationContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<BaseResponseModel<GetLiveListedEntriesPartialVm>> Handle(GetLiveListedEntriesPartialQuery request, CancellationToken cancellationToken)
        {
            var topicCategory = await _context.TopicCategories.FirstOrDefaultAsync(c=> c.Id == request.TopicCategoryId, cancellationToken);

            if (topicCategory == null)
                throw new BadRequestException("Kategori bulunamadı.");

            var entries = await _context.Topics
                .Where(x => x.TopicCategoryId == request.TopicCategoryId && x.Status == TopicStatus.Active)
                .OrderBy(x => EF.Functions.Random())
                .Take(10)
                .Select(x => new
                {
                    Topic = x,
                    FirstEntry = x.Entries.Where(w => w.Status == EntryStatus.Active).OrderBy(e => e.CreatedAt).FirstOrDefault()
                })
                .ProjectTo<LiveListedEntryPartialDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            return BaseResponseModel<GetLiveListedEntriesPartialVm>.Success(new GetLiveListedEntriesPartialVm
            {
                Entries = entries,
                TopicCategoryId = topicCategory.Id,
                TopicCategoryName = topicCategory.Name
            });
        }
    }
}
