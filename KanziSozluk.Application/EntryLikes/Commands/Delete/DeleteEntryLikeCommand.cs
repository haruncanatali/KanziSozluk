using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.EntryLikes.Commands.Delete
{
    public class DeleteEntryLikeCommand : IRequest<BaseResponseModel<Unit>>
    {
        public long Id { get; set; }

        public class Handler : IRequestHandler<DeleteEntryLikeCommand, BaseResponseModel<Unit>>
        {
            private readonly IApplicationContext _context;

            public Handler(IApplicationContext context)
            {
                _context = context;
            }

            public async Task<BaseResponseModel<Unit>> Handle(DeleteEntryLikeCommand request, CancellationToken cancellationToken)
            {
                EntryLike? entryLike = await _context.EntryLikes.FirstOrDefaultAsync(c=> c.Id == request.Id, cancellationToken);

                if (entryLike == null)
                    throw new BadRequestException("Silenecek beğeni bulunamadı.");

                _context.EntryLikes.Remove(entryLike);
                await _context.SaveChangesAsync(cancellationToken);

                return BaseResponseModel<Unit>.Success(Unit.Value, "Beğeni silme işlemi başarılı oldu.");
            }
        }
    }
}
