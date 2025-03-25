using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Entities;
using KanziSozluk.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Topics.Commands.Create
{
    public class CreateTopicCommand : IRequest<BaseResponseModel<long>>
    {
        public string Title { get; set; }
        public long TopicCategoryId { get; set; }

        public class Handler : IRequestHandler<CreateTopicCommand, BaseResponseModel<long>>
        {
            private readonly IApplicationContext _context;
            private readonly ICurrentUserService _currentUserService;

            public Handler(IApplicationContext context, ICurrentUserService currentUserService)
            {
                _context = context;
                _currentUserService = currentUserService;
            }

            public async Task<BaseResponseModel<long>> Handle(CreateTopicCommand request, CancellationToken cancellationToken)
            {
                bool isTopicCategoryExist = await _context
                    .TopicCategories.AnyAsync(x => x.Status == TopicCategoryStatus.Active && x.Id== request.TopicCategoryId, cancellationToken);

                if (isTopicCategoryExist.PNot())
                {
                    throw new BadRequestException("Konunun kategorisi bulunamadı veya konu kategorisi henüz aktif değildir.");
                }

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

                Topic topic = new Topic
                {
                    Title = request.Title,
                    TopicCategoryId = request.TopicCategoryId,
                    Status = TopicStatus.Active
                };

                await _context.Topics.AddAsync(topic, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);

                return BaseResponseModel<long>.Success(topic.Id, "Konu başarıyla oluşturuldu.");
            }
        }
    }
}
