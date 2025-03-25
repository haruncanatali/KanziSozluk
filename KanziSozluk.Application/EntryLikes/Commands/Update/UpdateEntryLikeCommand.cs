using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Entities;
using KanziSozluk.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.EntryLikes.Commands.Update
{
    public class UpdateEntryLikeCommand : IRequest<BaseResponseModel<long>>
    {
        public long Id { get; set; }
        public bool IsUpvote { get; set; }
        public int EntryId { get; set; }

        public class Handler : IRequestHandler<UpdateEntryLikeCommand, BaseResponseModel<long>>
        {
            private readonly IApplicationContext _context;
            private readonly ICurrentUserService _currentUserService;

            public Handler(IApplicationContext context, ICurrentUserService currentUserService)
            {
                _context = context;
                _currentUserService = currentUserService;
            }

            public async Task<BaseResponseModel<long>> Handle(UpdateEntryLikeCommand request, CancellationToken cancellationToken)
            {
                bool isEntryExist = await _context.Entries.AnyAsync(x => x.Id == request.EntryId, cancellationToken);

                if (isEntryExist.PNot())
                    throw new BadRequestException("Konu maddesi bulunamadı.");

                bool isAuthUser = await _context
                    .UsersPermissions
                    .Where(c => c.UserId == _currentUserService.UserId &&
                                ((c.Permission == (int)UserPermission.Admin) || c.Permission == (int)UserPermission.CanLike)
                    )
                    .AnyAsync(cancellationToken);

                if (isAuthUser.PNot())
                    throw new BadRequestException("Beğeni yetkileriniz bulunamamaktadır.");

                EntryLike? entryLike = await _context.EntryLikes.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if(entryLike == null)
                    throw new BadRequestException("Beğeni bulunamadı.");

                entryLike.IsUpvote = request.IsUpvote;
                entryLike.EntryId = request.EntryId;

                await _context.SaveChangesAsync(cancellationToken);

                return BaseResponseModel<long>.Success(entryLike.Id, "Beğeni işlemi başarıyla güncellendi.");
            }
        }
    }
}
