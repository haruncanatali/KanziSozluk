using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Entities;
using KanziSozluk.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Entries.Commands.Update
{
    public class UpdateEntryCommand : IRequest<BaseResponseModel<long>>
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public long TopicId { get; set; }
        public string Content { get; set; }
        public EntryStatus? Status { get; set; }

        public class Handler : IRequestHandler<UpdateEntryCommand, BaseResponseModel<long>>
        {
            private readonly IApplicationContext _context;
            private readonly ICurrentUserService _currentUserService;

            public Handler(IApplicationContext context, ICurrentUserService currentUserService)
            {
                _context = context;
                _currentUserService = currentUserService;
            }

            public async Task<BaseResponseModel<long>> Handle(UpdateEntryCommand request, CancellationToken cancellationToken)
            {
                Entry? entry = await _context.Entries.FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

                if (entry == null)
                    throw new BadRequestException("Güncellenecek konu maddesi bulunamadı.");

                bool isAuthUser = await _context
                    .UsersPermissions
                    .AnyAsync(c =>
                            (c.UserId == _currentUserService.UserId) &&
                            ((c.Permission == (int)UserPermission.Admin) ||
                             (c.Permission == (int)UserPermission.CanWriteEntry))
                        , cancellationToken);

                if (isAuthUser.PNot())
                    throw new BadRequestException("Bu işlemi yapmaya yetkiniz bulunmamaktadır.");

                entry.UserId = request.UserId;
                entry.TopicId = request.TopicId;
                entry.Content = request.Content;
                entry.Status = request.Status ?? entry.Status;

                await _context.SaveChangesAsync(cancellationToken);

                return BaseResponseModel<long>.Success(entry.Id, "Konu maddesi başarıyla güncellendi.");
            }
        }
    }
}
