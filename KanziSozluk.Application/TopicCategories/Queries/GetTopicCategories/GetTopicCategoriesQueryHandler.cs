using AutoMapper;
using AutoMapper.QueryableExtensions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.TopicCategories.Queries.Dtos;
using MediatR;

namespace KanziSozluk.Application.TopicCategories.Queries.GetTopicCategories
{
    public class GetTopicCategoriesQueryHandler : IRequestHandler<GetTopicCategoriesQuery, BaseResponseModel<GetTopicCategoriesVm>>
    {
        private readonly IApplicationContext _context;
        private readonly IMapper _mapper;

        public GetTopicCategoriesQueryHandler(IApplicationContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<BaseResponseModel<GetTopicCategoriesVm>> Handle(GetTopicCategoriesQuery request, CancellationToken cancellationToken)
        {
            var query = _context
                .TopicCategories
                .Where(c=> 
                    (request.Name == null || c.Name.ToLower().Contains(request.Name.ToLower())) &&
                    (request.Status == null || c.Status == request.Status)    
                )
                .ProjectTo<TopicCategoryDto>(_mapper.ConfigurationProvider);

            var (topicCategories, totalSize) = await query.PagingListAsync(request.Page, request.PageSize, cancellationToken);

            return BaseResponseModel<GetTopicCategoriesVm>.Success(new GetTopicCategoriesVm
            {
                TopicCategories = topicCategories,
                Page = request.Page,
                PageSize = request.PageSize,
                Total = totalSize
            }, "Başlık kategorileri başarıyla getirildi.");
        }
    }
}
