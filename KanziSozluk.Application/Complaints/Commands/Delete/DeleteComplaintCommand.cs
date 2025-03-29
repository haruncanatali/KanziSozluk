using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Complaints.Commands.Delete
{
    public class DeleteComplaintCommand : IRequest<BaseResponseModel<Unit>>
    {
        public long Id { get; set; }

        public class Handler : IRequestHandler<DeleteComplaintCommand, BaseResponseModel<Unit>>
        {
            private readonly IApplicationContext _context;

            public Handler(IApplicationContext context)
            {
                _context = context;
            }

            public async Task<BaseResponseModel<Unit>> Handle(DeleteComplaintCommand request, CancellationToken cancellationToken)
            {
                Complaint? complaint = await _context.Complaints.FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

                if (complaint == null)
                    throw new BadRequestException("Silinmek istenen şikayet bulunamadı.");

                _context.Complaints.Remove(complaint);
                await _context.SaveChangesAsync(cancellationToken);

                return BaseResponseModel<Unit>.Success(Unit.Value, "Şikayet başarıyla silindi.");
            }
        }
    }
}
