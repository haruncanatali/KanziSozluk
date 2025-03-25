using AutoMapper;
using AutoMapper.QueryableExtensions;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.TopicCategories.Queries.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.TopicCategories.Queries.GetTopicCategory
{
    public class GetTopicCategoryQueryHandler : IRequestHandler<GetTopicCategoryQuery, BaseResponseModel<GetTopicCategoryVm>>
    {
        private readonly IApplicationContext _context;
        private readonly IMapper _mapper;

        public GetTopicCategoryQueryHandler(IApplicationContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<BaseResponseModel<GetTopicCategoryVm>> Handle(GetTopicCategoryQuery request, CancellationToken cancellationToken)
        {
            TopicCategoryDto? topicCategory = await _context
                .TopicCategories
                .Where(c => c.Id == request.Id)
                .ProjectTo<TopicCategoryDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);

            return BaseResponseModel<GetTopicCategoryVm>
                .Success(
                    new GetTopicCategoryVm {TopicCategory = topicCategory}, 
                    "Başlık kategorisi" + (topicCategory != null ? " başarıyla getirildi." : " bulunamadı") 
                );
        }
    }
}
