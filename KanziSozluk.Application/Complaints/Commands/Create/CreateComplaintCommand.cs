using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Entities;
using KanziSozluk.Domain.Enums;
using MediatR;

namespace KanziSozluk.Application.Complaints.Commands.Create
{
    public class CreateComplaintCommand : IRequest<BaseResponseModel<long>>
    {
        public ComplaintType ComplaintType { get; set; }
        public string Content { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public long? UserId { get; set; }
        public long? EntryId { get; set; }

        public class Handler : IRequestHandler<CreateComplaintCommand, BaseResponseModel<long>>
        {
            private readonly IApplicationContext _context;

            public Handler(IApplicationContext context)
            {
                _context = context;
            }

            public async Task<BaseResponseModel<long>> Handle(CreateComplaintCommand request, CancellationToken cancellationToken)
            {
                Complaint entity = new Complaint
                {
                    ComplaintStatus = ComplaintStatus.Pending,
                    ComplaintType = request.ComplaintType,
                    Content = request.Content,
                    Name = request.Name,
                    Surname = request.Surname,
                    PhoneNumber = request.PhoneNumber,
                    Email = request.Email,
                    UserId = request.UserId,
                    EntryId = request.EntryId
                };

                await _context.Complaints.AddAsync(entity, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);

                return BaseResponseModel<long>.Success(entity.Id, "Şikayet başarıyla kaydedilmiştir.");
            }
        }
    }
}
