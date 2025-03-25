using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Entities;
using KanziSozluk.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.TopicCategories.Commands.Create
{
    public class CreateTopicCategoryCommand : IRequest<BaseResponseModel<long>>
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public class Handler : IRequestHandler<CreateTopicCategoryCommand, BaseResponseModel<long>>
        {
            private readonly IApplicationContext _context;
            private readonly ICurrentUserService _currentUserService;

            public Handler(IApplicationContext context, ICurrentUserService currentUserService)
            {
                _context = context;
                _currentUserService = currentUserService;
            }

            public async Task<BaseResponseModel<long>> Handle(CreateTopicCategoryCommand request, CancellationToken cancellationToken)
            {
                bool isExist = _context.TopicCategories.Any(x => x.Name.ToLower() == request.Name.ToLower());
                if(isExist)
                    throw new Exception("Bu başlık kategorisi zaten mevcuttur.");

                bool isAuthUser = await _context
                    .UsersPermissions
                    .AnyAsync(c =>
                            (c.UserId == _currentUserService.UserId) && (c.Permission == (int)UserPermission.Admin)
                    , cancellationToken);

                if(isAuthUser.PNot())
                    throw new Exception("Bu işlemi yapabilmek için gerekli yetkiye sahip değilsiniz.");

                var entity = new TopicCategory();
                entity.Name = request.Name;
                entity.Description = request.Description;
                entity.Status = TopicCategoryStatus.Passive;

                await _context.TopicCategories.AddAsync(entity, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);

                return BaseResponseModel<long>.Success(entity.Id, "Başlık kategorisi başarıyla sisteme eklendi.");
            }
        }
    }
}
