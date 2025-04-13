using AutoMapper;
using AutoMapper.QueryableExtensions;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Topics.Queries.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Topics.Queries.GetTopic
{
    public class GetTopicQueryHandler : IRequestHandler<GetTopicQuery, BaseResponseModel<GetTopicVm>>
    {
        private readonly IApplicationContext _context;
        private readonly IMapper _mapper;

        public GetTopicQueryHandler(IApplicationContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<BaseResponseModel<GetTopicVm>> Handle(GetTopicQuery request, CancellationToken cancellationToken)
        {
            TopicDto? topic = await _context
                .Topics
                .Where(c => c.Id == request.Id)
                .Include(c => c.TopicCategory)
                .Include(c => c.Entries)
                .ProjectTo<TopicDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);

            return BaseResponseModel<GetTopicVm>.Success(new GetTopicVm{Topic = topic}, "Konu " + (topic != null ? "başarıyla getirildi." : "bulunamadı."));
        }
    }
}
