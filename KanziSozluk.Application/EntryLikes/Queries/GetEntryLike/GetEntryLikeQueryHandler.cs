using AutoMapper;
using AutoMapper.QueryableExtensions;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.EntryLikes.Queries.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.EntryLikes.Queries.GetEntryLike
{
    public class GetEntryLikeQueryHandler : IRequestHandler<GetEntryLikeQuery, BaseResponseModel<GetEntryLikeVm>>
    {
        private readonly IApplicationContext _context;
        private readonly IMapper _mapper;

        public GetEntryLikeQueryHandler(IApplicationContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<BaseResponseModel<GetEntryLikeVm>> Handle(GetEntryLikeQuery request, CancellationToken cancellationToken)
        {
            EntryLikeDto? entryLike = await _context
                .EntryLikes
                .Where(c=>c.Id == request.Id)
                .ProjectTo<EntryLikeDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);

            return BaseResponseModel<GetEntryLikeVm>.Success(new GetEntryLikeVm{EntryLike = entryLike}, "Beğeni başarıyla getirildi.");
        }
    }
}
