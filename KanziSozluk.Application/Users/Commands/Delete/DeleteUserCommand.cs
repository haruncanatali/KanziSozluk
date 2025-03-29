using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Managers;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Enums;
using KanziSozluk.Domain.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Users.Commands.Delete
{
    public class DeleteUserCommand : IRequest<BaseResponseModel<Unit>>
    {
        public long Id { get; set; }

        public class Handler : IRequestHandler<DeleteUserCommand, BaseResponseModel<Unit>>
        {
            private readonly UserManager<User> _userManager;
            private readonly IApplicationContext _context;
            private readonly IFileManager _fileManager;

            public Handler(UserManager<User> userManager, IApplicationContext context, IFileManager fileManager)
            {
                _userManager = userManager;
                _context = context;
                _fileManager = fileManager;
            }

            public async Task<BaseResponseModel<Unit>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
            {
                User? user = await _userManager.FindByIdAsync(request.Id.ToString());

                if(user == null)
                    throw new NotFoundException($"Kullanıcı bulunamadı. Id => {request.Id}");

                await using var transaction =
                    await ((DbContext)_context).Database.BeginTransactionAsync(cancellationToken);

                try
                {
                    var entries = await _context.Entries.Where(x => x.CreatedBy == request.Id)
                        .ToListAsync(cancellationToken);
                    if (entries?.Count > 0)
                    {
                        var entryIds = entries.Select(x => x.Id).ToList();
                        var entryLikes = await _context.EntryLikes.Where(x => entryIds.Contains(x.EntryId))
                            .ToListAsync(cancellationToken);

                        if (entryLikes?.Count > 0)
                        {
                            _context.EntryLikes.RemoveRange(entryLikes);
                            await _context.SaveChangesAsync(cancellationToken);
                        }

                        _context.Entries.RemoveRange(entries);
                        await _context.SaveChangesAsync(cancellationToken);
                    }

                    string? photoPath = user.ProfilePhoto;

                    IdentityResult result = await _userManager.DeleteAsync(user);

                    if (result.Succeeded)
                    {
                        await _fileManager.DeleteAsync(photoPath, FileRoot.UserProfile);

                        await transaction.CommitAsync(cancellationToken);

                        return BaseResponseModel<Unit>.Success(Unit.Value,
                            $"Kullanıcı başarıyla silindi. Id => {request.Id}");
                    }
                    
                    throw new BadRequestException($"Kullanıcı silinirken bir hata oluştu. Mesaj => {result.Errors}");
                }
                catch (Exception e)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    throw new BadRequestException($"İşlem sırasında bir hata oluştu: {e.Message}");
                }
            }
        }
    }
}
