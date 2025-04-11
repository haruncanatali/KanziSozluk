using AutoMapper;
using AutoMapper.QueryableExtensions;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Users.Queries.Dtos;
using KanziSozluk.Domain.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KanziSozluk.Application.Users.Queries.GetUsers
{
    public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, BaseResponseModel<GetUsersVm>>
    {
        private readonly UserManager<User> _userManager;
        private readonly IMapper _mapper;

        public GetUsersQueryHandler(UserManager<User> userManager, IMapper mapper)
        {
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<BaseResponseModel<GetUsersVm>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
        {
            var query = _userManager.Users
                .Where(c =>
                    (request.FirstName == null || c.FirstName.ToLower().Contains(request.FirstName.ToLower())) &&
                    (request.Email == null || c.Email.ToLower().Contains(request.Email.ToLower())) &&
                    (request.UserName == null || c.UserName.ToLower().Contains(request.UserName.ToLower())) &&
                    (request.Surname == null || c.Surname.ToLower().Contains(request.Surname.ToLower())) &&
                    (request.EmailConfirmed == null || c.EmailConfirmed == request.EmailConfirmed) &&
                    (request.UserStatus == null || c.Status == request.UserStatus)
                )
                .Include(c=>c.UserRoles)
                .ThenInclude(c=>c.Role)
                .ProjectTo<UserDto>(_mapper.ConfigurationProvider);

            var (users, totalSize) = await query.PagingListAsync(request.Page, request.PageSize, cancellationToken);

            users = users.OrderBy(c => c.CreatedAt).ToList();

            return BaseResponseModel<GetUsersVm>.Success(
                new GetUsersVm
                {
                    Users = users, Page = request.Page, PageSize = request.PageSize, Total = totalSize
                }, "Kullanıcılar başarıyla getirildi."
            );
        }
    }
}
