using FluentValidation;

namespace KanziSozluk.Application.Users.Commands.Create
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            RuleFor(c => c.FirstName)
                .NotEmpty()
                .WithMessage("Ad boş olamaz.")
                .Length(2, 75)
                .WithMessage("Ad [1,75] karakter aralığında olmalıdır.");
            RuleFor(c => c.Surname)
                .NotEmpty()
                .WithMessage("Soyad boş olamaz.")
                .Length(2, 75)
                .WithMessage("Soyad [1,75] karakter aralığında olmalıdır.");
            RuleFor(c => c.Birthdate)
                .NotNull()
                .WithMessage("Doğum tarihi boş olamaz.");
            RuleFor(c => c.Gender)
                .NotNull()
                .WithMessage("Cinsiyet boş olamaz.");
            RuleFor(c => c.Username)
                .NotNull()
                .WithMessage("Kullanıcı adı boş olamaz.")
                .Length(2, 25)
                .WithMessage("Kullanıcı adı [2,25] karakter aralığında olmalıdır.");
            RuleFor(c => c.Email)
                .NotNull()
                .WithMessage("E-posta boş olamaz.")
                .EmailAddress()
                .WithMessage("Girilen E-posta formatı hatalıdır.");
            RuleFor(c => c.Phone)
                .NotNull()
                .WithMessage("Telefon numarası boş olamaz.")
                .Matches(@"^(\d{11})$")
                .WithMessage("Telefon numarası en fazla 11 haneli olmalıdır.");
            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Şifre boş olamaz.")
                .MinimumLength(8)
                .WithMessage("Şifre uzunluğunuz en az 8 olmalıdır.")
                .Matches(@"[A-Z]+")
                .WithMessage("Şifreniz en az bir büyük harf içermelidir.")
                .Matches(@"[a-z]+")
                .WithMessage("Şifreniz en az bir küçük harf içermelidir.")
                .Matches(@"[0-9]+")
                .WithMessage("Parolanız en az bir sayı içermelidir.")
                .Matches(@"[\!\?\*\.]+")
                .WithMessage("Şifreniz en az bir tane (!? *.) içermelidir.");
        }
    }
}
