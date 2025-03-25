using FluentValidation;

namespace KanziSozluk.Application.Roles.Commands.Delete
{
    public class DeleteRoleCommandValidator : AbstractValidator<DeleteRoleCommand>
    {
        public DeleteRoleCommandValidator()
        {
            RuleFor(c => c.Id).NotEmpty()
                .WithMessage("Silinecek rol seçilmelidir.");
        }
    }
}
