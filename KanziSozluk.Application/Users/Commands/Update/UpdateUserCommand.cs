using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Enums;
using KanziSozluk.Domain.Identity;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Users.Commands.Update
{
    public class UpdateUserCommand : IRequest<BaseResponseModel<long>>
    {
        public long Id { get; set; }
        public string? FirstName { get; set; }
        public string? Surname { get; set; }
        public DateTime? Birthdate { get; set; }
        public Gender? Gender { get; set; }
        public UserStatus? UserStatus { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public IFormFile? Photo { get; set; }
        public string? RoleName { get; set; }

        public class Handler : IRequestHandler<UpdateUserCommand, BaseResponseModel<long>>
        {
            private readonly UserManager<User> _userManager;
            private readonly RoleManager<Role> _roleManager;
            private readonly IApplicationContext _context;
            private readonly IFileManager _fileManager;
            private readonly ICurrentUserService _currentUserService;

            public Handler(UserManager<User> userManager, RoleManager<Role> roleManager, IFileManager fileManager,
                IApplicationContext context, ICurrentUserService currentUserService)
            {
                _userManager = userManager;
                _roleManager = roleManager;
                _fileManager = fileManager;
                _context = context;
                _currentUserService = currentUserService;
            }

            public async Task<BaseResponseModel<long>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
            {
                try
                {
                    var user = await _userManager.FindByIdAsync(request.Id.ToString());

                    if (user == null)
                        throw new NotFoundException($"Kullanıcı bulunamadı. Id => {request.Id}");

                    if (!string.IsNullOrWhiteSpace(request.Email) && request.Email != user.Email)
                    {
                        bool emailExists = await _context.Users.AnyAsync(x => x.Email == request.Email, cancellationToken);
                        if (emailExists)
                            throw new BadRequestException("Bu E-Posta zaten başka bir kullanıcı tarafından kullanılıyor.");
                    }

                    if (!string.IsNullOrWhiteSpace(request.Username) && request.Username != user.UserName)
                    {
                        bool usernameExists = await _context.Users.AnyAsync(x => x.UserName == request.Username, cancellationToken);
                        if (usernameExists)
                            throw new BadRequestException("Bu kullanıcı adı zaten başka bir kullanıcı tarafından kullanılıyor.");
                    }

                    if (!string.IsNullOrWhiteSpace(request.FirstName)) user.FirstName = request.FirstName;
                    if (!string.IsNullOrWhiteSpace(request.Surname)) user.Surname = request.Surname;
                    if (request.Birthdate.HasValue) user.Birthdate = request.Birthdate.Value;
                    if (request.Gender.HasValue) user.Gender = request.Gender.Value;
                    if (request.UserStatus.HasValue) user.Status = request.UserStatus.Value;
                    if (!string.IsNullOrWhiteSpace(request.Email)) user.Email = request.Email;
                    if (!string.IsNullOrWhiteSpace(request.Username)) user.UserName = request.Username;
                    if (!string.IsNullOrWhiteSpace(request.Phone)) user.PhoneNumber = request.Phone;

                    if (request.Photo != null)
                    {
                        user.ProfilePhoto = await _fileManager.TakeUploadActionAsync(request.Photo, FileRoot.UserProfile);
                    }

                    if (request.RoleName.IsNullOrWhiteSpaceOrEmpty().PNot())
                    {
                        request.RoleName = request.RoleName.SafeTrim();

                        if (request.RoleName.SafeContains(","))
                        {
                            var selectedRoles = request.RoleName.Split(",").Select(x => x.SafeTrim()).ToList();
                            var rolesExists = await _roleManager.Roles
                                .Where(x => selectedRoles.Contains(x.Name))
                                .Select(x => x.Name)
                                .ToListAsync(cancellationToken);

                            if (rolesExists.Count != selectedRoles.Count)
                            {
                                throw new BadRequestException("Girilen rollerden biri sistemde bulunmuyor.");
                            }
                            else
                            {
                                await _userManager.AddToRolesAsync(user, selectedRoles);
                            }
                        }
                        else
                        {
                            var existingRoles = await _userManager.GetRolesAsync(user);
                            await _userManager.RemoveFromRolesAsync(user, existingRoles);

                            var roleExists = await _roleManager.RoleExistsAsync(request.RoleName);
                            if (!roleExists)
                            {
                                throw new BadRequestException("Belirtilen rol sistemde bulunmuyor.");
                            }

                            await _userManager.AddToRoleAsync(user, request.RoleName);
                        }
                    }

                    user.UpdatedAt = DateTime.Now;
                    user.UpdatedBy = _currentUserService.UserId != 0 ? _currentUserService.UserId : user.Id;

                    var updateResult = await _userManager.UpdateAsync(user);
                    if (!updateResult.Succeeded)
                    {
                        throw new BadRequestException($"Kullanıcı güncellenirken hata meydana geldi: {string.Join(", ", updateResult.Errors.Select(e => e.Description))}");
                    }

                    return BaseResponseModel<long>.Success(user.Id, $"Kullanıcı başarıyla güncellendi. Username:{user.Email}");
                }
                catch (Exception e)
                {
                    throw new BadRequestException($"Kullanıcı ({request.Email}) güncellenirken hata meydana geldi. Hata: {e.Message}");
                }
            }
        }
    }
}
