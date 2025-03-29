using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Entities;
using KanziSozluk.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Complaints.Commands.Update
{
    public class UpdateComplaintCommand : IRequest<BaseResponseModel<long>>
    {
        public long Id { get; set; }
        public ComplaintStatus ComplaintStatus { get; set; }
        public ComplaintType ComplaintType { get; set; }
        public string Content { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public long? UserId { get; set; }
        public long? EntryId { get; set; }

        public class Handler : IRequestHandler<UpdateComplaintCommand, BaseResponseModel<long>>
        {
            private readonly IApplicationContext _context;

            public Handler(IApplicationContext context)
            {
                _context = context;
            }

            public async Task<BaseResponseModel<long>> Handle(UpdateComplaintCommand request, CancellationToken cancellationToken)
            {
                Complaint? complaint = await _context.Complaints.FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

                if (complaint == null)
                    throw new BadRequestException("Güncellenmek istenen şikayet bulunamadı.");

                complaint.ComplaintStatus = request.ComplaintStatus;
                complaint.ComplaintType = request.ComplaintType;
                complaint.Content = request.Content;
                complaint.Name = request.Name;
                complaint.Surname = request.Surname;
                complaint.PhoneNumber = request.PhoneNumber;
                complaint.Email = request.Email;
                complaint.UserId = request.UserId;
                complaint.EntryId = request.EntryId;

                await _context.SaveChangesAsync(cancellationToken);

                return BaseResponseModel<long>.Success(complaint.Id, "Şikayet başarıyla güncellenmiştir.");
            }
        }
    }
}
