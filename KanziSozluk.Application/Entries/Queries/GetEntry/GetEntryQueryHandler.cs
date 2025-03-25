using AutoMapper;
using AutoMapper.QueryableExtensions;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Entries.Queries.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Entries.Queries.GetEntry
{
    public class GetEntryQueryHandler : IRequestHandler<GetEntryQuery, BaseResponseModel<GetEntryVm>>
    {
        private readonly IApplicationContext _context;
        private readonly IMapper _mapper;

        public GetEntryQueryHandler(IApplicationContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<BaseResponseModel<GetEntryVm>> Handle(GetEntryQuery request, CancellationToken cancellationToken)
        {
            EntryDto? entry = await _context.Entries
                .Where(c=>c.Id == request.Id)
                .Include(c=>c.Topic)
                .Include(e => e.User)
                .Include(e => e.EntryLikes)
                .ProjectTo<EntryDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);

            return BaseResponseModel<GetEntryVm>.Success(new GetEntryVm
            {
                Entry = entry
            }, "Madde başarıyla getirildi.");
        }
    }
}
