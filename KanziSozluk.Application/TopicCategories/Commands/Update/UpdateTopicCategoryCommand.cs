using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.TopicCategories.Commands.Update
{
    public class UpdateTopicCategoryCommand : IRequest<BaseResponseModel<long>>
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public TopicCategoryStatus? Status { get; set; }

        public class Handler : IRequestHandler<UpdateTopicCategoryCommand, BaseResponseModel<long>>
        {
            private readonly IApplicationContext _context;
            private readonly ICurrentUserService _currentUserService;

            public Handler(IApplicationContext context, ICurrentUserService currentUserService)
            {
                _context = context;
                _currentUserService = currentUserService;
            }

            public async Task<BaseResponseModel<long>> Handle(UpdateTopicCategoryCommand request, CancellationToken cancellationToken)
            {
                var entity = await _context.TopicCategories.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (entity == null)
                    throw new BadRequestException("Güncellenecek başlık kategorisi bulunamadı.");

                bool isAuthUser = await _context
                    .UsersPermissions
                    .AnyAsync(c =>
                            (c.UserId == _currentUserService.UserId) && (c.Permission == (int)UserPermission.Admin)
                    , cancellationToken);

                if (isAuthUser.PNot())
                    throw new Exception("Bu işlemi yapabilmek için gerekli yetkiye sahip değilsiniz.");

                entity.Name = request.Name;
                entity.Description = request.Description;
                if (request.Status != null)
                    entity.Status = (TopicCategoryStatus)request.Status;

                await _context.SaveChangesAsync(cancellationToken);

                return BaseResponseModel<long>.Success(entity.Id, "Başlık kategorisi başarıyla güncellendi.");
            }
        }
    }
}
