using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Entities;
using KanziSozluk.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Entries.Commands.Create
{
    public class CreateEntryCommand : IRequest<BaseResponseModel<long>>
    {
        public string Content { get; set; }
        public long UserId { get; set; }
        public long TopicId { get; set; }

        public class Handler : IRequestHandler<CreateEntryCommand, BaseResponseModel<long>>
        {
            private readonly IApplicationContext _context;
            private readonly ICurrentUserService _currentUserService;

            public Handler(IApplicationContext context, ICurrentUserService currentUserService)
            {
                _context = context;
                _currentUserService = currentUserService;
            }

            public async Task<BaseResponseModel<long>> Handle(CreateEntryCommand request, CancellationToken cancellationToken)
            {
                bool isTopicExist = await _context.Topics.AnyAsync(x => x.Id == request.TopicId, cancellationToken);

                if (isTopicExist.PNot())
                    throw new BadRequestException("Konu bulunamadı.");

                bool isUserExist = await _context.Users.AnyAsync(x => x.Id == request.UserId, cancellationToken);

                if (isUserExist.PNot())
                    throw new BadRequestException("Kullanıcı bulunamadı.");

                bool isAuthUser = await _context
                    .UsersPermissions
                    .AnyAsync(c =>
                            (c.UserId == _currentUserService.UserId) &&
                            ((c.Permission == (int)UserPermission.Admin) ||
                             (c.Permission == (int)UserPermission.CanWriteEntry))
                        , cancellationToken);

                if (isAuthUser.PNot())
                    throw new BadRequestException("Bu işlemi yapmaya yetkiniz bulunmamaktadır.");

                Entry entry = new Entry
                {
                    Content = request.Content,
                    UserId = request.UserId,
                    TopicId = request.TopicId,
                    Status = EntryStatus.Active
                };

                await _context.Entries.AddAsync(entry, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);

                return BaseResponseModel<long>.Success(entry.Id, "Konu maddesi başarıyla oluşturuldu.");
            }
        }
    }
}
