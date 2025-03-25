using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Entries.Commands.Delete
{
    public class DeleteEntryCommand : IRequest<BaseResponseModel<Unit>>
    {
        public long Id { get; set; }

        public class Handler : IRequestHandler<DeleteEntryCommand, BaseResponseModel<Unit>>
        {
            private readonly IApplicationContext _context;

            public Handler(IApplicationContext context)
            {
                _context = context;
            }

            public async Task<BaseResponseModel<Unit>> Handle(DeleteEntryCommand request, CancellationToken cancellationToken)
            {
                Entry? entry = await _context.Entries.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if(entry == null)
                    throw new BadRequestException("Konu maddesi bulunamadı.");

                var entryLikes = await _context.EntryLikes.Where(x => x.EntryId == request.Id).ToListAsync(cancellationToken);

                if (entryLikes.Count > 0)
                {
                    _context.EntryLikes.RemoveRange(entryLikes);
                    await _context.SaveChangesAsync(cancellationToken);
                }

                _context.Entries.Remove(entry);
                await _context.SaveChangesAsync(cancellationToken);

                return BaseResponseModel<Unit>.Success(Unit.Value, "Konu maddesi başarıyla silindi.");
            }
        }
    }
}
