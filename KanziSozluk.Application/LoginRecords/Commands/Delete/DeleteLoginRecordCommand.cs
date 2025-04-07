using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.LoginRecords.Commands.Delete
{
    public class DeleteLoginRecordCommand : IRequest<BaseResponseModel<Unit>>
    {
        public long Id { get; set; }

        public class Handler : IRequestHandler<DeleteLoginRecordCommand, BaseResponseModel<Unit>>
        {
            private readonly IApplicationContext _context;

            public Handler(IApplicationContext context)
            {
                _context = context;
            }

            public async Task<BaseResponseModel<Unit>> Handle(DeleteLoginRecordCommand request, CancellationToken cancellationToken)
            {
                LoginRecord? loginRecord = await _context.LoginRecords.FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

                if (loginRecord == null)
                    throw new BadRequestException("Silinmek istenen giriş kaydı bulunamadı.");

                _context.LoginRecords.Remove(loginRecord);
                await _context.SaveChangesAsync(cancellationToken);

                return BaseResponseModel<Unit>.Success(Unit.Value, "Giriş kaydı başarıyla silindi.");
            }
        }
    }
}
