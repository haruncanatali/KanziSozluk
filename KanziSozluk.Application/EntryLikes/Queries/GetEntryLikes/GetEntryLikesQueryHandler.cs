using AutoMapper;
using AutoMapper.QueryableExtensions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.EntryLikes.Queries.Dtos;
using MediatR;

namespace KanziSozluk.Application.EntryLikes.Queries.GetEntryLikes
{
    public class GetEntryLikesQueryHandler : IRequestHandler<GetEntryLikesQuery, BaseResponseModel<GetEntryLikesVm>>
    {
        private readonly IApplicationContext _context;
        private readonly IMapper _mapper;

        public GetEntryLikesQueryHandler(IApplicationContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<BaseResponseModel<GetEntryLikesVm>> Handle(GetEntryLikesQuery request, CancellationToken cancellationToken)
        {
            var query = _context
                .EntryLikes
                .Where(c =>
                    (request.EntryId == null || c.EntryId == request.EntryId) &&
                    (request.UserId == null || c.CreatedBy == request.UserId)
                )
                .ProjectTo<EntryLikeDto>(_mapper.ConfigurationProvider);

            var (entryLikes, totalSize) = await query.PagingListAsync(request.Page, request.PageSize, cancellationToken);

            return BaseResponseModel<GetEntryLikesVm>.Success(new GetEntryLikesVm
            {
                EntryLikes = entryLikes,
                Page = request.Page,
                PageSize = request.PageSize,
                Total = totalSize
            });
        }
    }
}
