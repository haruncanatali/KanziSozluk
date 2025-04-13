using AutoMapper;
using AutoMapper.QueryableExtensions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.TopicCategories.Queries.Dtos;
using KanziSozluk.Application.Topics.Queries.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Topics.Queries.GetTopics
{
    public class GetTopicsQueryHandler : IRequestHandler<GetTopicsQuery, BaseResponseModel<GetTopicsVm>>
    {
        private readonly IApplicationContext _context;
        private readonly IMapper _mapper;

        public GetTopicsQueryHandler(IApplicationContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<BaseResponseModel<GetTopicsVm>> Handle(GetTopicsQuery request, CancellationToken cancellationToken)
        {
            var query = _context
                .Topics
                .Where(c =>
                    (request.CreatedBy == null || c.CreatedBy == request.CreatedBy) &&
                    (request.Title == null || c.Title.ToLower().Contains(request.Title.ToLower())) &&
                    (request.TopicCategoryId == null || c.TopicCategoryId == request.TopicCategoryId) &&
                    (request.Status == null || c.Status == request.Status)
                )
                .Include(c=>c.TopicCategory)
                .Include(c=>c.Entries)
                .OrderBy(c=>c.CreatedAt)
                .ProjectTo<TopicDto>(_mapper.ConfigurationProvider);

            var (topics, totalSize) = await query.PagingListAsync(request.Page, request.PageSize, cancellationToken);

            return BaseResponseModel<GetTopicsVm>.Success(new GetTopicsVm{Topics = topics, Page = request.Page, PageSize = request.PageSize, Total = totalSize});
        }
    }
}
