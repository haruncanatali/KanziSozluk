using FluentValidation;

namespace KanziSozluk.Application.UsersPermissions.Commands.Delete
{
    public class DeleteUserPermissionCommandValidator : AbstractValidator<DeleteUserPermissionCommand>
    {
        public DeleteUserPermissionCommandValidator()
        {
            RuleFor(c => c.Id)
                .NotNull()
                .WithMessage("Silenecek kullanıcı izni seçilmelidir.");
        }
    }
}
