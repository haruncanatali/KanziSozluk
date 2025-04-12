using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Interfaces.SignalR;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Users.Commands.VerifyAccount;
using KanziSozluk.Domain.Entities;
using KanziSozluk.Domain.Enums;
using KanziSozluk.Domain.Identity;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Users.Commands.Create
{
    public class CreateUserCommand : IRequest<BaseResponseModel<long>>
    {
        public string FirstName { get; set; }
        public string Surname { get; set; }
        public DateTime Birthdate { get; set; }
        public Gender Gender { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public IFormFile? Photo { get; set; }
        public string? RoleName { get; set; }

        public class Handler : IRequestHandler<CreateUserCommand, BaseResponseModel<long>>
        {
            private readonly UserManager<User> _userManager;
            private readonly RoleManager<Role> _roleManager;
            private readonly IApplicationContext _context;
            private readonly IFileManager _fileManager;
            private readonly ICurrentUserService _currentUserService;
            private readonly IUserNotificationService _userNotificationService;
            private readonly IMailManager _mailManager;

            public Handler(UserManager<User> userManager, RoleManager<Role> roleManager, IFileManager fileManager,
                IApplicationContext context, ICurrentUserService currentUserService, IUserNotificationService userNotificationService, IMailManager mailManager)
            {
                _userManager = userManager;
                _roleManager = roleManager;
                _fileManager = fileManager;
                _context = context;
                _currentUserService = currentUserService;
                _userNotificationService = userNotificationService;
                _mailManager = mailManager;
            }

            public async Task<BaseResponseModel<long>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
            {
                await using var transaction =
                    await ((DbContext)_context).Database.BeginTransactionAsync(cancellationToken);

                try
                {
                    bool dublicateControl = await _context.Users.AnyAsync(x => x.Email == request.Email, cancellationToken);
                    if(!dublicateControl)
                        dublicateControl = await _context.Users.AnyAsync(x => x.UserName == request.Username, cancellationToken);

                    if (dublicateControl)
                    {
                        throw new BadRequestException("Eklenmek istenen kullanıcı mükerrer kontrolden geçemedi. Aynı kullanıcı adı veya E-Posta'ya sahip kullanıcı sistemde mevcut görünüyor.");
                    }

                    User entity = new()
                    {
                        CreatedAt = DateTime.Now,
                        FirstName = request.FirstName,
                        Surname = request.Surname,
                        UserName = request.Username,
                        Email = request.Email,
                        Gender = request.Gender,
                        Birthdate = request.Birthdate,
                        RefreshToken = String.Empty,
                        RefreshTokenExpiredTime = DateTime.Now,
                        PhoneNumber = request.Phone,
                        Status = UserStatus.Passive,
                        EmailConfirmed = false,
                        VerificationCode = Guid.NewGuid().ToString().SafeSubstring(0,16),
                        VerificationValidityTime = DateTime.Now.AddDays(7)
                    };

                    var response = await _userManager.CreateAsync(entity, request.Password);

                    bool userInAdminRole = false;

                    if (response.Succeeded)
                    {
                        Role? normalRole = await _roleManager.FindByNameAsync("Normal");

                        if (normalRole == null)
                        {
                            await _roleManager.CreateAsync(new Role
                            {
                                Name = "Normal"
                            });
                        }

                        if (request.RoleName != null)
                        {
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
                                        if (selectedRoles.Contains("Admin"))
                                            userInAdminRole = true;
                                        await _userManager.AddToRolesAsync(entity, selectedRoles);
                                    }
                                }
                                else
                                {
                                    var existingRoles = await _userManager.GetRolesAsync(entity);
                                    await _userManager.RemoveFromRolesAsync(entity, existingRoles);

                                    var roleExists = await _roleManager.RoleExistsAsync(request.RoleName);
                                    if (!roleExists)
                                    {
                                        throw new BadRequestException("Belirtilen rol sistemde bulunmuyor.");
                                    }

                                    if (request.RoleName.SafeContains("Admin"))
                                        userInAdminRole = true;

                                    await _userManager.AddToRoleAsync(entity, request.RoleName);
                                }
                            }
                        }
                        else
                        {
                            await _userManager.AddToRoleAsync(entity, "Normal");
                        }
                    }
                    else
                    {
                        throw new BadRequestException($"Kullanıcı eklenirken hata meydana geldi.");
                    }

                    entity.ProfilePhoto = await _fileManager.TakeUploadActionAsync(request.Photo, FileRoot.UserProfile);
                    entity.CreatedBy = _currentUserService.UserId != 0 ? _currentUserService.UserId : entity.Id;
                    
                    await _userManager.UpdateAsync(entity);

                    bool isUserAdmin = await _userManager.IsInRoleAsync(entity, "Admin");
                    List<UsersPermission> permissions = new List<UsersPermission>();

                    if (isUserAdmin)
                    {
                        _userNotificationService.NotifyUserCreatedAsync($"{entity.FullName}({entity.UserName}) kullanıcısı admin olarak sisteme eklendi.");
                        permissions = GetPermissionsWithoutNotSavingDb([0], entity.Id);
                    }
                    else
                    {
                        permissions = GetPermissionsWithoutNotSavingDb([2,3], entity.Id);
                    }

                    await _context.UsersPermissions.AddRangeAsync(permissions, cancellationToken);
                    await _context.SaveChangesAsync(cancellationToken);

                    if (userInAdminRole.PNot())
                    {
                        var sendVerificationMailResponse = await _mailManager.PrepareVerificationMail(_userManager, entity);
                        if (sendVerificationMailResponse.PNot())
                            throw new BadRequestException("Doğrulama mesajı gönderilirken sistem hatası meydana geldi.");
                    }
                    else
                    {
                        entity.EmailConfirmed = true;
                        entity.Status = UserStatus.Active;
                        await _userManager.UpdateAsync(entity);
                    }

                    await transaction.CommitAsync(cancellationToken);

                    return BaseResponseModel<long>.Success(entity.Id, $"Kullanıcı başarıyla eklendi. Lütfen E-Posta adresinize gelen doğrulama linkini onaylayınız. Username:{request.Email}");
                }
                catch (Exception e)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    throw new BadRequestException($"Kullanıcı ({request.Email}) eklenirken hata meydana geldi. Hata: {e.Message}");
                }
            }

            public List<UsersPermission> GetPermissionsWithoutNotSavingDb(List<int> permissionsIds, long userId)
            {
                List<UsersPermission> retVal = new List<UsersPermission>();

                if (permissionsIds?.Count == 0)
                    return retVal;

                permissionsIds = permissionsIds.Distinct().ToList();
                foreach (var permissionId in permissionsIds)
                {
                    retVal.Add(new UsersPermission
                    {
                        UserId = userId,
                        Permission = permissionId
                    });
                }

                return retVal;
            }
        }
    }
}
