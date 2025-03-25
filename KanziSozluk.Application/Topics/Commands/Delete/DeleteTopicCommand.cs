using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Topics.Commands.Delete
{
    public class DeleteTopicCommand : IRequest<BaseResponseModel<Unit>>
    {
        public long Id { get; set; }

        public class Handler : IRequestHandler<DeleteTopicCommand, BaseResponseModel<Unit>>
        {
            private readonly IApplicationContext _context;

            public Handler(IApplicationContext context)
            {
                _context = context;
            }

            public async Task<BaseResponseModel<Unit>> Handle(DeleteTopicCommand request, CancellationToken cancellationToken)
            {
                var entity = await _context.Topics.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (entity == null)
                {
                    throw new BadRequestException("Silinecek konu bulunamadı.");
                }

                bool isEntryExists = await _context.Entries.AnyAsync(x => x.TopicId == request.Id && x.Status == EntryStatus.Active, cancellationToken);

                if (isEntryExists)
                {
                    throw new BadRequestException("Bu konunun aktif maddeleri bulunduğundan silinemiyor.");
                }

                _context.Topics.Remove(entity);
                await _context.SaveChangesAsync(cancellationToken);

                return BaseResponseModel<Unit>.Success(Unit.Value, "Konu başarıyla silindi.");
            }
        }
    }
}
