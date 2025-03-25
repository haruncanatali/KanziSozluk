using FluentValidation;

namespace KanziSozluk.Application.Roles.Commands.Create
{
    public class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommand>
    {
        public CreateRoleCommandValidator()
        {
            RuleFor(c => c.Name).NotEmpty()
                .WithMessage("Rol adı girilmelidir.");
        }
    }
}
