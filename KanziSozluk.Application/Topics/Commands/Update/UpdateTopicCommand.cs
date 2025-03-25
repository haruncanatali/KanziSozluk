using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Topics.Commands.Update
{
    public class UpdateTopicCommand : IRequest<BaseResponseModel<long>>
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public long TopicCategoryId { get; set; }
        public TopicStatus? Status { get; set; }

        public class Handler : IRequestHandler<UpdateTopicCommand, BaseResponseModel<long>>
        {
            private readonly IApplicationContext _context;
            private readonly ICurrentUserService _currentUserService;

            public Handler(IApplicationContext context, ICurrentUserService currentUserService)
            {
                _context = context;
                _currentUserService = currentUserService;
            }

            public async Task<BaseResponseModel<long>> Handle(UpdateTopicCommand request, CancellationToken cancellationToken)
            {
                var entity = await _context.Topics.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if(entity == null)
                    throw new BadRequestException("Güncellenecek konu bulunamadı.");

                bool isAuthUser = await _context
                    .UsersPermissions
                    .AnyAsync(c =>
                            (c.UserId == _currentUserService.UserId) &&
                            ((c.Permission == (int)UserPermission.Admin) ||
                            (c.Permission == (int)UserPermission.CanOpenTopic))
                        , cancellationToken);

                if (isAuthUser.PNot())
                {
                    throw new BadRequestException("Bu işlemi yapabilmek için gerekli yetkiye sahip değilsiniz.");
                }

                entity.Title = request.Title;
                entity.TopicCategoryId = request.TopicCategoryId;
                if(request.Status != null)
                    entity.Status = (TopicStatus)request.Status;

                await _context.SaveChangesAsync(cancellationToken);

                return BaseResponseModel<long>.Success(entity.Id, "Konu başarıyla güncellendi.");
            }
        }
    }
}
