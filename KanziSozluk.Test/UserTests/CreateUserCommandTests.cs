using Moq;
using KanziSozluk.Application.Users.Commands.Create;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Domain.Identity;
using Microsoft.AspNetCore.Identity;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using KanziSozluk.Domain.Enums;
using KanziSozluk.Application.Common.Interfaces.SignalR;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Http;

public class CreateUserCommandTests
{
    [Fact]
    public async Task Should_Create_User_Successfully()
    {
        // Arrange
        var userManagerMock = MockUserManager<User>();
        var roleManagerMock = MockRoleManager<Role>();
        var fileManagerMock = new Mock<IFileManager>();
        var currentUserServiceMock = new Mock<ICurrentUserService>();
        var notificationServiceMock = new Mock<IUserNotificationService>();

        // DbSet<User> mock'u
        var userDbSetMock = CreateMockUserDbSet(new List<User>());
        var appContextMock = new Mock<IApplicationContext>();
        appContextMock.Setup(x => x.Users).Returns(userDbSetMock.Object);

        userManagerMock.Setup(x => x.CreateAsync(It.IsAny<User>(), It.IsAny<string>()))
                       .ReturnsAsync(IdentityResult.Success);

        userManagerMock.Setup(x => x.UpdateAsync(It.IsAny<User>()))
                       .ReturnsAsync(IdentityResult.Success);

        userManagerMock.Setup(x => x.IsInRoleAsync(It.IsAny<User>(), "Admin"))
            .ReturnsAsync(true); // test için admin değil diyelim

        fileManagerMock.Setup(x => x.Upload(It.IsAny<IFormFile>(), It.IsAny<FileRoot>()))
            .Returns("UserProfile/default_user_profile.jpg");

        currentUserServiceMock.Setup(x => x.UserId).Returns(1);

        notificationServiceMock.Verify(x =>
                x.NotifyUserCreatedAsync(It.Is<string>(msg => msg.Contains("admin"))),
            Times.Once);

        var command = new CreateUserCommand
        {
            FirstName = "Test",
            Surname = "User",
            Username = "testuser",
            Password = "Password123!",
            Email = "test@example.com",
            Gender = Gender.Male,
            Phone = "1234567890",
            Birthdate = DateTime.Now.AddYears(-20),
        };

        var handler = new CreateUserCommand.Handler(
            userManagerMock.Object,
            roleManagerMock.Object,
            fileManagerMock.Object,
            appContextMock.Object,
            currentUserServiceMock.Object,
            notificationServiceMock.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Succeeded.Should().BeTrue();
    }

    // Yardımcı metot: DbSet<User> mock'u
    private static Mock<DbSet<User>> CreateMockUserDbSet(List<User> users)
    {
        var queryable = users.AsQueryable();

        var mockSet = new Mock<DbSet<User>>();
        mockSet.As<IAsyncEnumerable<User>>()
            .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
            .Returns(new TestAsyncEnumerator<User>(queryable.GetEnumerator()));

        mockSet.As<IQueryable<User>>()
            .Setup(m => m.Provider)
            .Returns(new TestAsyncQueryProvider<User>(queryable.Provider));
        mockSet.As<IQueryable<User>>()
            .Setup(m => m.Expression).Returns(queryable.Expression);
        mockSet.As<IQueryable<User>>()
            .Setup(m => m.ElementType).Returns(queryable.ElementType);
        mockSet.As<IQueryable<User>>()
            .Setup(m => m.GetEnumerator()).Returns(() => queryable.GetEnumerator());

        return mockSet;
    }



    // Yardımcı sınıf: Async Enumerator
    internal class TestAsyncEnumerator<T> : IAsyncEnumerator<T>
    {
        private readonly IEnumerator<T> _inner;

        public TestAsyncEnumerator(IEnumerator<T> inner)
        {
            _inner = inner;
        }

        public ValueTask DisposeAsync() => new();
        public T Current => _inner.Current;
        public ValueTask<bool> MoveNextAsync() => new(_inner.MoveNext());
    }

    // Yardımcı sınıf: Async Query Provider
    internal class TestAsyncQueryProvider<TEntity> : IAsyncQueryProvider
    {
        private readonly IQueryProvider _inner;

        internal TestAsyncQueryProvider(IQueryProvider inner)
        {
            _inner = inner;
        }

        public IQueryable CreateQuery(Expression expression) => new TestAsyncEnumerable<TEntity>(expression);

        public IQueryable<TElement> CreateQuery<TElement>(Expression expression) =>
            new TestAsyncEnumerable<TElement>(expression);

        public object Execute(Expression expression) => _inner.Execute(expression);

        public TResult Execute<TResult>(Expression expression) => _inner.Execute<TResult>(expression);

        public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default) =>
            Task.FromResult(Execute<TResult>(expression)).Result;
    }

    internal class TestAsyncEnumerable<T> : EnumerableQuery<T>, IAsyncEnumerable<T>, IQueryable<T>
    {
        public TestAsyncEnumerable(IEnumerable<T> enumerable) : base(enumerable) { }

        public TestAsyncEnumerable(Expression expression) : base(expression) { }

        public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default)
            => new TestAsyncEnumerator<T>(this.AsEnumerable().GetEnumerator());

        IQueryProvider IQueryable.Provider => new TestAsyncQueryProvider<T>(this);
    }

    // Yardımcı metot: UserManager mock'u
    private static Mock<UserManager<TUser>> MockUserManager<TUser>() where TUser : class
    {
        var store = new Mock<IUserStore<TUser>>();
        return new Mock<UserManager<TUser>>(store.Object, null, null, null, null, null, null, null, null);
    }

    // Yardımcı metot: RoleManager mock'u
    private static Mock<RoleManager<TRole>> MockRoleManager<TRole>() where TRole : class
    {
        var store = new Mock<IRoleStore<TRole>>();
        return new Mock<RoleManager<TRole>>(store.Object, null, null, null, null);
    }
}