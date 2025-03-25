using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.TopicCategories.Commands.Delete
{
    public class DeleteTopicCategoryCommand : IRequest<BaseResponseModel<Unit>>
    {
        public long Id { get; set; }

        public class Handler : IRequestHandler<DeleteTopicCategoryCommand, BaseResponseModel<Unit>>
        {
            private readonly IApplicationContext _context;
            private readonly ICurrentUserService _currentUserService;

            public Handler(IApplicationContext context, ICurrentUserService currentUserService)
            {
                _context = context;
                _currentUserService = currentUserService;
            }

            public async Task<BaseResponseModel<Unit>> Handle(DeleteTopicCategoryCommand request, CancellationToken cancellationToken)
            {
                var entity = await _context
                    .TopicCategories
                    .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

                if (entity == null)
                    throw new BadRequestException("Silinecek başlık kategorisi bulunamadı.");

                bool isAuthUser = await _context
                    .UsersPermissions
                    .AnyAsync(c =>
                            (c.UserId == _currentUserService.UserId) && (c.Permission == (int)UserPermission.Admin)
                        , cancellationToken);

                if (isAuthUser.PNot())
                    throw new Exception("Bu işlemi yapabilmek için gerekli yetkiye sahip değilsiniz.");

                var topicCount = await _context
                    .Topics
                    .CountAsync(t => t.TopicCategoryId == request.Id, cancellationToken);

                if (topicCount > 0)
                    throw new BadRequestException("Bu başlık kategorisinin başlıkları bulunduğundan silme işlemi askıya alınmıştır.");

                _context.TopicCategories.Remove(entity);
                await _context.SaveChangesAsync(cancellationToken);

                return BaseResponseModel<Unit>.Success(Unit.Value, "Başlık kategorisi başarıyla silindi.");
            }
        }
    }
}
